import { describe, test, expect } from 'vitest';
import { readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { dirname, join } from 'node:path';
import { COMMAND_KINDS, set_kinds } from '../command_kinds.js';

// The names of the public properties of `class Command` in Data.cs,
// the one true list. When a command is put into the C# and not into
// COMMAND_KINDS, the first test here is red.
function command_names_in_csharp() {
    const path = join(dirname(fileURLToPath(import.meta.url)), '../../../../Scripts/Model/Data.cs');
    const text = readFileSync(path, 'utf-8');
    const start = text.indexOf('public class Command {');
    const end = text.indexOf('public class ', start + 1);
    return [...text.slice(start, end).matchAll(/public [\w<>?]+ (\w+) \{ get; set; \}/g)].map(m => m[1]);
}

describe('COMMAND_KINDS', () => {
    test('holds every command that Data.cs has, and no other', () => {
        const names = command_names_in_csharp();
        expect(names.length).toBeGreaterThan(0);
        expect([...COMMAND_KINDS].sort()).toEqual([...names].sort());
    });
});

describe('set_kinds', () => {
    test('gives the names that are set, with the two for an NPC', () => {
        const command = { update_need: [{ key: 'curiosity', delta: -25 }], request_deed: { motion: 'walk' }, reset_flags: true };
        expect(set_kinds(command).sort()).toEqual(['request_deed', 'reset_flags', 'update_need']);
    });

    test('leaves out null, false, and a name that Command does not have', () => {
        expect(set_kinds({ set_flag: null, reset_flags: false, set_flgg: { key: 'a' } })).toEqual([]);
    });
});
