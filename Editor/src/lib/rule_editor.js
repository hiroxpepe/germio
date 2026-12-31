// The full rule-editing form: a checklist of every Command kind, each
// with its own small set of fields, wired to command_form.js's pure
// read/write functions so the editor never re-implements that logic.
import { OP_NAMES, command_to_form_state, form_state_to_command } from './command_form.js';
import { check_condition_syntax } from './condition_syntax.js';
import { escape_attr, escape_html } from './escape.js';

const KIND_FIELDS = {
    set_flag: [{ key: 'key', label: 'key', type: 'text' }, { key: 'value', label: 'value', type: 'checkbox' }],
    update_counter: [
        { key: 'key', label: 'key', type: 'text' }, { key: 'delta', label: 'delta', type: 'number' },
        { key: 'op', label: 'op', type: 'select', options: OP_NAMES },
        { key: 'from', label: 'from (such as counters.time, or empty)', type: 'text' },
    ],
    update_inventory: [{ key: 'key', label: 'key', type: 'text' }, { key: 'delta', label: 'delta', type: 'number' }],
    request_transition: [{ key: 'value', label: 'value', type: 'text' }],
    request_notify: [{ key: 'value', label: 'value', type: 'text' }],
    set_persistence: [{ key: 'key', label: 'key', type: 'text' }, { key: 'value', label: 'value', type: 'text' }],
    record_event: [{ key: 'kind', label: 'kind', type: 'text' }, { key: 'target_id', label: 'target_id', type: 'text' }],
    request_signal: [{ key: 'id', label: 'id', type: 'text' }, { key: 'after', label: 'after (seconds)', type: 'number' }],
    reset_flags: [],
    reset_counters: [],
    reset_inventory: [],
    reset_history: [],
};

function field_input(kind, field, current) {
    const value = current !== undefined ? current : '';
    if (field.type === 'checkbox') {
        return `<label><input type="checkbox" data-kind-field="${kind}:${field.key}" ${value ? 'checked' : ''} /> ${field.label}</label>`;
    }
    if (field.type === 'select') {
        const options = field.options.map(o => `<option value="${escape_attr(o)}" ${o === value ? 'selected' : ''}>${o}</option>`).join('');
        return `<div><label>${field.label}</label><select data-kind-field="${kind}:${field.key}">${options}</select></div>`;
    }
    const value_attr = kind in { request_transition: 1, request_notify: 1 } && field.key === 'value'
        ? ` data-value-field="${kind}"` : '';
    return `<div><label>${field.label}</label><input type="${field.type}"${field.type === 'number' ? ' step="any"' : ''} data-kind-field="${kind}:${field.key}"${value_attr} value="${escape_attr(value)}" /></div>`;
}

export function render_rule_editor(container, rule, on_save, on_delete, known_state) {
    const state = command_to_form_state(rule.command);
    const kept_names = Object.keys(state.kept);
    const known_keys = known_state
        ? [
            ...Object.keys(known_state.flags || {}).map(k => `flags.${k}`),
            ...Object.keys(known_state.counters || {}).map(k => `counters.${k}`),
            ...Object.keys(known_state.inventory || {}).map(k => `inventory.${k}`),
        ]
        : [];
    container.innerHTML = `
    <div><label>trigger <input type="text" data-field="trigger" value="${escape_attr(rule.trigger)}" /></label></div>
    <div>
      <label>condition <input type="text" data-field="condition" value="${escape_attr(rule.condition || '')}" list="known-condition-keys" /></label>
      <datalist id="known-condition-keys">
        ${known_keys.map(k => `<option value="${escape_attr(k)}"></option>`).join('')}
      </datalist>
    </div>
    <div><label>once <input type="checkbox" data-field="once" ${rule.once ? 'checked' : ''} /></label></div>
    <div id="command-kinds"></div>
    ${kept_names.length === 0 ? '' : `<div data-kept>no form for these, kept as they are: ${escape_html(kept_names.join(', '))}</div>`}
    <div data-condition-error style="color: #a02020;"></div>
    <button data-action="save">save</button>
    <button data-action="delete">delete rule</button>
  `;

    const kinds_el = container.querySelector('#command-kinds');
    const enabled_kinds = { ...Object.fromEntries(Object.keys(KIND_FIELDS).map(k => [k, state[k].enabled])) };

    function render_kinds() {
        kinds_el.innerHTML = Object.entries(KIND_FIELDS).map(([kind, fields]) => {
            const enabled = enabled_kinds[kind];
            const field_html = enabled
                ? fields.map(f => field_input(kind, f, state[kind][f.key])).join(' ')
                : '';
            return `<div>
        <label><input type="checkbox" data-command-kind="${kind}" ${enabled ? 'checked' : ''} /> <span class="badge badge-${kind}">${kind.replace('request_', '').replace('_', ' ')}</span></label>
        ${field_html}
      </div>`;
        }).join('');

        for (const kind of Object.keys(KIND_FIELDS)) {
            kinds_el.querySelector(`[data-command-kind="${kind}"]`).addEventListener('change', (e) => {
                enabled_kinds[kind] = e.target.checked;
                render_kinds();
            });
        }
    }
    render_kinds();

    function read_form_state() {
        const read_state = command_to_form_state({});
        for (const [kind, fields] of Object.entries(KIND_FIELDS)) {
            read_state[kind].enabled = enabled_kinds[kind];
            for (const field of fields) {
                const el = kinds_el.querySelector(`[data-kind-field="${kind}:${field.key}"]`);
                if (!el) continue;
                read_state[kind][field.key] = field.type === 'checkbox' ? el.checked
                    : field.type === 'number' ? Number(el.value) : el.value;
            }
        }
        read_state.kept = state.kept;
        return read_state;
    }

    container.querySelector('[data-action="save"]').addEventListener('click', () => {
        const condition = container.querySelector('[data-field="condition"]').value;
        const error = check_condition_syntax(condition);
        const error_el = container.querySelector('[data-condition-error]');
        if (error) {
            error_el.textContent = error;
            return;
        }
        error_el.textContent = '';
        if (!on_save) return;
        on_save({
            ...rule,
            trigger: container.querySelector('[data-field="trigger"]').value,
            ...(rule.condition === undefined && condition === '' ? {} : { condition }),
            once: container.querySelector('[data-field="once"]').checked,
            command: form_state_to_command(read_form_state()),
        });
    });

    container.querySelector('[data-action="delete"]').addEventListener('click', () => {
        if (on_delete) on_delete();
    });
}
