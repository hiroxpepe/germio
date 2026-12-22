// @vitest-environment jsdom
import { describe, test, expect, vi } from 'vitest';
import { render_rule_editor } from '../rule_editor.js';

function sample_rule() {
    return {
        id: 'rule_a', trigger: 'vol_home', condition: 'flags.is_beat',
        command: { request_notify: 'level_clear' }, once: true,
    };
}

describe('render_rule_editor', () => {
    test('shows the rule\'s current trigger and condition in the fields', () => {
        const container = document.createElement('div');
        render_rule_editor(container, sample_rule());
        expect(container.querySelector('[data-field="trigger"]').value).toBe('vol_home');
        expect(container.querySelector('[data-field="condition"]').value).toBe('flags.is_beat');
    });

    test('checks the box for a command kind the rule already has set', () => {
        const container = document.createElement('div');
        render_rule_editor(container, sample_rule());
        expect(container.querySelector('[data-command-kind="request_notify"]').checked).toBe(true);
        expect(container.querySelector('[data-command-kind="set_flag"]').checked).toBe(false);
    });

    test('shows a colored badge next to each command kind in the checklist', () => {
        const container = document.createElement('div');
        render_rule_editor(container, sample_rule());
        const row = container.querySelector('[data-command-kind="request_notify"]').closest('div');
        expect(row.querySelector('.badge-request_notify')).not.toBeNull();
    });

    test('calls on_save with an updated rule when Save is clicked', () => {
        const container = document.createElement('div');
        let saved_rule = null;
        render_rule_editor(container, sample_rule(), (rule) => { saved_rule = rule; });

        container.querySelector('[data-field="trigger"]').value = 'signal_btn_start_pressed';
        container.querySelector('[data-action="save"]').click();

        expect(saved_rule.trigger).toBe('signal_btn_start_pressed');
        expect(saved_rule.command).toEqual({ request_notify: 'level_clear' });
    });

    test('turning on a second command kind adds it alongside the first on save', () => {
        const container = document.createElement('div');
        let saved_rule = null;
        render_rule_editor(container, sample_rule(), (rule) => { saved_rule = rule; });

        container.querySelector('[data-command-kind="request_transition"]').checked = true;
        container.querySelector('[data-command-kind="request_transition"]').dispatchEvent(new Event('change'));
        container.querySelector('[data-value-field="request_transition"]').value = 'level_2';
        container.querySelector('[data-action="save"]').click();

        expect(saved_rule.command).toEqual({ request_notify: 'level_clear', request_transition: 'level_2' });
    });

    test('calls on_delete when the delete button is clicked', () => {
        const container = document.createElement('div');
        const on_delete = vi.fn();
        render_rule_editor(container, sample_rule(), null, on_delete);
        container.querySelector('[data-action="delete"]').click();
        expect(on_delete).toHaveBeenCalledOnce();
    });

    test('offers the known flag/counter/inventory keys as autocomplete on the condition field', () => {
        const container = document.createElement('div');
        render_rule_editor(container, sample_rule(), null, null, {
            flags: { is_beat: false }, counters: { score: 0 }, inventory: { key_item: 0 },
        });
        const options = Array.from(container.querySelectorAll('datalist option')).map(o => o.value);
        expect(options).toContain('flags.is_beat');
        expect(options).toContain('counters.score');
        expect(options).toContain('inventory.key_item');
    });

    test('a broken condition shows a message and does not call on_save', () => {
        const container = document.createElement('div');
        let saved = false;
        render_rule_editor(container, sample_rule(), () => { saved = true; });
        container.querySelector('[data-field="condition"]').value = '(flags.is_beat';
        container.querySelector('[data-action="save"]').click();
        expect(saved).toBe(false);
        expect(container.querySelector('[data-condition-error]').textContent).toContain('Unbalanced');
    });

    test('puts a command-kind sub-field\'s label above its input, not inline beside it', () => {
        const container = document.createElement('div');
        render_rule_editor(container, sample_rule());
        // set_flag is not enabled on sample_rule(), so turn it on first.
        container.querySelector('[data-command-kind="set_flag"]').checked = true;
        container.querySelector('[data-command-kind="set_flag"]').dispatchEvent(new Event('change'));
        const key_field_after = container.querySelector('[data-kind-field="set_flag:key"]');
        expect(key_field_after.parentElement.tagName).not.toBe('LABEL');
    });

    test('fixing a broken condition and saving again works normally', () => {
        const container = document.createElement('div');
        let saved_rule = null;
        render_rule_editor(container, sample_rule(), (rule) => { saved_rule = rule; });
        container.querySelector('[data-field="condition"]').value = '(flags.is_beat';
        container.querySelector('[data-action="save"]').click();
        container.querySelector('[data-field="condition"]').value = 'flags.is_beat';
        container.querySelector('[data-action="save"]').click();
        expect(saved_rule.condition).toBe('flags.is_beat');
    });
});

describe('a save keeps what the form does not know', () => {
    function save(rule, change) {
        const container = document.createElement('div');
        let saved_rule = null;
        render_rule_editor(container, rule, (r) => { saved_rule = r; });
        if (change) change(container);
        container.querySelector('[data-action="save"]').click();
        return { saved_rule, container };
    }

    const deed_rule = {
        id: 'r', trigger: 't', actor: 'cat', condition: 'flags.a', once: false,
        command: { request_deed: { motion: 'walk', until: { near: 1.5 } }, update_need: [{ key: 'curiosity', delta: -25 }] },
    };

    test('a change of the condition alone leaves request_deed and update_need as they were', () => {
        const { saved_rule } = save(deed_rule, (c) => { c.querySelector('[data-field="condition"]').value = 'flags.b'; });
        expect(saved_rule).toEqual({ ...deed_rule, condition: 'flags.b' });
    });

    test('a command put in with the form stands beside the ones that are kept', () => {
        const { saved_rule } = save(deed_rule, (c) => {
            const box = c.querySelector('[data-command-kind="reset_flags"]');
            box.checked = true;
            box.dispatchEvent(new Event('change'));
        });
        expect(saved_rule.command).toEqual({ ...deed_rule.command, reset_flags: true });
    });

    test('the form names what it keeps, and says nothing when there is nothing', () => {
        const { container } = save(deed_rule);
        expect(container.querySelector('[data-kept]').textContent).toContain('request_deed, update_need');
        expect(save(sample_rule()).container.querySelector('[data-kept]')).toBeNull();
    });

    test('a condition that was left out, and not touched, is still left out', () => {
        const { saved_rule } = save({ id: 'r', trigger: 't', command: { reset_flags: true }, once: false });
        expect(saved_rule).toEqual({ id: 'r', trigger: 't', command: { reset_flags: true }, once: false });
    });
});
