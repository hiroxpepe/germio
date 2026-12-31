// The Node's own property panel: scene, name, its next[] list, and the
// first values that hold only in this node and those under it.
// Wired to node_editing.js's pure functions so this file only ever
// builds the DOM and reads what a person typed — the actual data
// changes always happen in the already-tested library functions.
import { update_node_field, add_next_entry, remove_next_entry } from './node_editing.js';
import { escape_attr } from './escape.js';
import { render_state_panel } from './state_panel.js';
import { with_all_groups } from './scenario_file.js';

export function render_node_panel(container, node, on_change) {
    container.innerHTML = `
    <div>
      <label>scene</label>
      <input type="text" data-field="scene" value="${escape_attr(node.scene || '')}" />
    </div>
    <div>
      <label>name</label>
      <input type="text" data-field="name" value="${escape_attr(node.name || '')}" />
    </div>
    <button data-action="save-node">Save node</button>
    <div>
      <label>next</label>
      <div id="next-list"></div>
      <button data-action="add-next">+ Add next</button>
    </div>
    <div>
      <label>initial_state (only for this node and those under it)</label>
      <div id="node-state"></div>
    </div>
  `;

    container.querySelector('[data-action="save-node"]').addEventListener('click', () => {
        if (!on_change) return;
        let updated = update_node_field({ ...node, children: [] }, node.id, 'scene', container.querySelector('[data-field="scene"]').value);
        updated = update_node_field(updated, node.id, 'name', container.querySelector('[data-field="name"]').value);
        on_change({ ...node, scene: updated.scene, name: updated.name });
    });

    const next_list_el = container.querySelector('#next-list');
    next_list_el.innerHTML = node.next.map((entry, index) => `
    <div data-next-index="${index}">
      <input type="text" data-field="next-id" value="${escape_attr(entry.id)}" />
      <input type="text" data-field="next-condition" value="${escape_attr(entry.condition || '')}" />
      <button data-action="remove-next">remove</button>
    </div>
  `).join('');

    next_list_el.querySelectorAll('[data-next-index]').forEach((row) => {
        const index = Number(row.dataset.nextIndex);
        row.querySelector('[data-action="remove-next"]').addEventListener('click', () => {
            if (on_change) on_change(remove_next_entry(node, index));
        });
    });

    container.querySelector('[data-action="add-next"]').addEventListener('click', () => {
        if (on_change) on_change(add_next_entry(node, '', ''));
    });

    render_state_panel(container.querySelector('#node-state'), with_all_groups(node.initial_state), (state) => {
        if (!on_change) return;
        const rest = { ...node };
        delete rest.initial_state;
        const filled = Object.fromEntries(Object.entries(state).filter(([, group]) => Object.keys(group).length > 0));
        on_change(Object.keys(filled).length === 0 ? rest : { ...rest, initial_state: filled });
    }, null);
}
