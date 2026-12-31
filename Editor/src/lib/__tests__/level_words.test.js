// @vitest-environment jsdom
// The first values of one level, a number that comes from another one,
// and a signal that a rule sends (TASK-130).
import { describe, test, expect } from 'vitest';
import { render_rule_editor } from '../rule_editor.js';
import { render_node_panel } from '../node_panel.js';
import { validate_scenario } from '../validator.js';
import { parse_scenario, serialize_scenario, state_at } from '../scenario_file.js';

function open_rule(command) {
    const container = document.createElement('div');
    let saved = null;
    render_rule_editor(container, { id: 'r', trigger: 't', condition: '', once: false, command }, (rule) => { saved = rule; });
    return {
        field: (name) => container.querySelector(`[data-kind-field="${name}"]`),
        turn_on: (kind) => {
            const box = container.querySelector(`[data-command-kind="${kind}"]`);
            box.checked = true;
            box.dispatchEvent(new Event('change'));
        },
        save: () => { container.querySelector('[data-action="save"]').click(); return saved.command; },
    };
}

describe('the rule editor', () => {
    test('writes a signal with its time', () => {
        const form = open_rule({});
        form.turn_on('request_signal');
        form.field('request_signal:id').value = 'safe_end';
        form.field('request_signal:after').value = '1.5';
        expect(form.save()).toEqual({ request_signal: { id: 'safe_end', after: 1.5 } });
    });

    test('writes where a number comes from, and leaves it out when it is empty', () => {
        const form = open_rule({ update_counter: { key: 'score', from: 'counters.time', delta: 10, op: 'Add' } });
        expect(form.field('update_counter:from').value).toBe('counters.time');
        expect(form.save()).toEqual({ update_counter: { key: 'score', from: 'counters.time', delta: 10, op: 'Add' } });
        form.field('update_counter:from').value = '';
        expect(form.save()).toEqual({ update_counter: { key: 'score', delta: 10, op: 'Add' } });
    });

    // The game knows Add, Sub and Set, in small letters too.
    test.each([['Sub', 'Sub'], ['sub', 'Sub'], ['set', 'Set'], [undefined, 'Add']])('opens and saves the op %s as %s', (op, saved) => {
        expect(open_rule({ update_counter: { key: 'a', delta: 1, op } }).save().update_counter.op).toBe(saved);
    });
});

describe('the node panel', () => {
    const node = { id: 'a', scene: 'A', name: 'A', next: [], rules: [], children: [] };
    function open_node(one) {
        const container = document.createElement('div');
        const out = { container, saved: null };
        render_node_panel(container, one, (changed) => { out.saved = changed; });
        return out;
    }

    test('gives a level its own first value', () => {
        const panel = open_node(node);
        panel.container.querySelector('[data-add-key="counters"]').value = 'need';
        panel.container.querySelector('[data-add-value="counters"]').value = '5';
        panel.container.querySelector('[data-action="add-counters"]').click();
        expect(panel.saved).toEqual({ ...node, initial_state: { counters: { need: 5 } } });
    });

    test('takes the whole part out with its last value', () => {
        const panel = open_node({ ...node, initial_state: { counters: { need: 5 } } });
        panel.container.querySelector('[data-entry-key="need"] [data-action="remove"]').click();
        expect(panel.saved).toEqual(node);
    });

    test('shows no node of the game and no button for what is kept', () => {
        const { container } = open_node({ ...node, initial_state: { counters: { need: 5 } } });
        expect(container.querySelector('[data-field="current_node"]')).toBeNull();
        expect(container.querySelector('[data-action="keep"]')).toBeNull();
    });
});

function scenario_with(rules, parts = {}) {
    return parse_scenario(JSON.stringify({
        initial_state: { counters: { score: 0, time: 9 } }, keep: parts.keep,
        root: { id: 'root', initial_state: { counters: { life: 10, need: 3 } }, children: [{ id: 'a', scene: 'A', rules, initial_state: parts.initial_state }] },
    }));
}

function told(scenario, ...ids) {
    return validate_scenario(scenario).map((one) => one.rule_id).filter((id) => ids.includes(id));
}

describe('the checks', () => {
    const counter = (from, delta) => [{ id: 'r', trigger: 't', condition: 'counters.time > 0', command: { update_counter: { key: 'score', from, delta } } }];

    test.each([['counters.time', 0, ['V041']], ['time', 1, ['V042']], ['flags.a', 1, ['V042']], ['counters.tame', 1, ['V043']], ['counters.life', 1, []], ['counters.time', 1, []]])('from %s with delta %s', (from, delta, ids) => {
        expect(told(scenario_with(counter(from, delta)), 'V041', 'V042', 'V043')).toEqual(ids);
    });

    test.each([['', 1, ['V044']], [' ', 1, ['V044']], ['a', -1, ['V044']], ['a', 0, []], ['a', undefined, []]])('a signal with id "%s" and after %s', (id, after, ids) => {
        expect(told(scenario_with([{ id: 'r', trigger: 't', condition: '', command: { request_signal: { id, after } } }]), 'V044', 'V010')).toEqual(ids);
    });

    test('a value of a level is known there, and one that is kept has no use there', () => {
        const rules = [{ id: 'r', trigger: 't', condition: 'counters.only_here > 0', command: { request_notify: 'x' } }];
        expect(told(scenario_with(rules, { initial_state: { counters: { only_here: 1 } } }), 'V002', 'V045')).toEqual([]);
        expect(told(scenario_with(rules), 'V002')).toEqual(['V002']);
        expect(told(scenario_with([], { keep: ['counters.time'], initial_state: { counters: { time: 1 } } }), 'V045')).toEqual(['V045']);
    });
});

test('state_at gives the values that a node starts with', () => {
    const scenario = scenario_with([], { initial_state: { counters: { need: 5 }, flags: { dark: true } } });
    expect(state_at(scenario, 'a').counters).toEqual({ score: 0, time: 9, life: 10, need: 5 });
    expect(state_at(scenario, 'a').flags).toEqual({ dark: true });
    expect(state_at(scenario, 'root').counters.need).toBe(3);
});

test('the first values of a level stay in the file', () => {
    const scenario = scenario_with([], { initial_state: { counters: { need: 5 } } });
    expect(JSON.parse(serialize_scenario(scenario)).root.children[0].initial_state).toEqual({ counters: { need: 5 } });
});
