import { describe, test, expect } from 'vitest';
import { parse_scenario, serialize_scenario } from '../scenario_file.js';

// A small, but complete, sample of germio.json's own top-level shape:
// schema_version, initial_state, and the root Node tree.
function sample_json_text() {
    return JSON.stringify({
        schema_version: 1,
        initial_state: {
            flags: { is_beat: false },
            counters: { score: 0 },
            inventory: {},
            persistence: {},
            current_node: 'title',
        },
        root: {
            id: 'title',
            scene: 'Title',
            name: 'Title',
            children: [
                { id: 'levels', scene: '', name: 'Levels', children: [], rules: [], next: [] },
            ],
            rules: [],
            next: [],
        },
    });
}

describe('keep', () => {
    test('stays in the file, between initial_state and root', () => {
        const scenario = parse_scenario(sample_json_text());
        scenario.keep = ['counters.score'];
        const text = serialize_scenario(scenario);
        expect(Object.keys(JSON.parse(text))).toEqual(['schema_version', 'initial_state', 'keep', 'root']);
        expect(parse_scenario(text).keep).toEqual(['counters.score']);
    });

    test('is empty for a file without it, and is not written then', () => {
        const scenario = parse_scenario(sample_json_text());
        expect(scenario.keep).toEqual([]);
        expect(JSON.parse(serialize_scenario(scenario))).not.toHaveProperty('keep');
    });
});

describe('parse_scenario', () => {
    test('reads schema_version as a number', () => {
        const scenario = parse_scenario(sample_json_text());
        expect(scenario.schema_version).toBe(1);
    });

    test('reads initial_state.flags', () => {
        const scenario = parse_scenario(sample_json_text());
        expect(scenario.initial_state.flags.is_beat).toBe(false);
    });

    test('reads the root Node, with its nested children intact', () => {
        const scenario = parse_scenario(sample_json_text());
        expect(scenario.root.id).toBe('title');
        expect(scenario.root.children[0].id).toBe('levels');
    });

    test('fills in an empty children array on a leaf node missing it entirely', () => {
        // germio's own C# JSON writer omits an empty array/collection
        // field rather than writing "children": [] — a real leaf node
        // in a real germio.json has no "children" key at all.
        const text = JSON.stringify({
            schema_version: 1,
            initial_state: { flags: {}, counters: {}, inventory: {}, persistence: {}, current_node: 'a' },
            root: { id: 'a', scene: '', name: '', rules: [], next: [] },
        });
        const scenario = parse_scenario(text);
        expect(scenario.root.children).toEqual([]);
    });

    test('fills in a missing rules and next array too, for the same reason', () => {
        const text = JSON.stringify({
            schema_version: 1,
            initial_state: { flags: {}, counters: {}, inventory: {}, persistence: {}, current_node: 'a' },
            root: { id: 'a', scene: 'S', name: '' },
        });
        const scenario = parse_scenario(text);
        expect(scenario.root.rules).toEqual([]);
        expect(scenario.root.next).toEqual([]);
    });

    test('fills in a missing children array on a node nested deep, not just the root', () => {
        const text = JSON.stringify({
            schema_version: 1,
            initial_state: { flags: {}, counters: {}, inventory: {}, persistence: {}, current_node: 'a' },
            root: {
                id: 'a', scene: '', name: '', rules: [], next: [],
                children: [{ id: 'b', scene: 'S', name: '' }],
            },
        });
        const scenario = parse_scenario(text);
        expect(scenario.root.children[0].children).toEqual([]);
    });

    test('throws a clear error on text that is not valid JSON at all', () => {
        expect(() => parse_scenario('{ not json')).toThrow();
    });
});

describe('serialize_scenario', () => {
    test('round-trips: parse then serialize gives back an equal object', () => {
        const original = parse_scenario(sample_json_text());
        const round_tripped = parse_scenario(serialize_scenario(original));
        expect(round_tripped).toEqual(original);
    });

    test('writes valid, parseable JSON text', () => {
        const scenario = parse_scenario(sample_json_text());
        const text = serialize_scenario(scenario);
        expect(() => JSON.parse(text)).not.toThrow();
    });

    test('keeps the field order germio.json itself uses at the top level', () => {
        const scenario = parse_scenario(sample_json_text());
        const text = serialize_scenario(scenario);
        const keys = Object.keys(JSON.parse(text));
        expect(keys).toEqual(['schema_version', 'initial_state', 'root']);
    });
});

describe('what is left out is read in the same way as Data.cs', () => {
    function parse_with_rule(rule) {
        return parse_scenario(JSON.stringify({
            schema_version: 1, initial_state: {}, root: { id: 'a', scene: 'S', rules: [rule] },
        }));
    }

    test('a rule with no once is once: true, and a false one stays false', () => {
        expect(parse_with_rule({ id: 'r', trigger: 't', command: {} }).root.rules[0].once).toBe(true);
        expect(parse_with_rule({ id: 'r', trigger: 't', command: {}, once: false }).root.rules[0].once).toBe(false);
    });

    test('a rule with no command, or null, gets an empty one', () => {
        expect(parse_with_rule({ id: 'r', trigger: 't' }).root.rules[0].command).toEqual({});
        expect(parse_with_rule({ id: 'r', trigger: 't', command: null }).root.rules[0].command).toEqual({});
    });

    test('a rule on a child node is filled in too', () => {
        const scenario = parse_scenario(JSON.stringify({
            schema_version: 1, initial_state: {},
            root: { id: 'a', children: [{ id: 'b', scene: 'S', rules: [{ id: 'r', trigger: 't' }] }] },
        }));
        expect(scenario.root.children[0].rules[0].once).toBe(true);
    });

    test('a state with a list left out gets an empty one, and what is there is kept', () => {
        const root = { id: 'a', scene: 'S' };
        const some = parse_scenario(JSON.stringify({ schema_version: 1, initial_state: { flags: { x: true }, current_team: 'red' }, root }));
        expect(some.initial_state).toEqual({ flags: { x: true }, counters: {}, inventory: {}, persistence: {}, current_team: 'red' });
        const none = parse_scenario(JSON.stringify({ schema_version: 1, root }));
        expect(none.initial_state).toEqual({ flags: {}, counters: {}, inventory: {}, persistence: {} });
    });
});
