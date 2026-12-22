// Builds the one-line summary text shown on a rule card in the tree
// view: the trigger, every command field that is actually set, and a
// once/repeats badge — so a person can tell what a rule does without
// opening its full editor.

import { set_kinds } from './command_kinds.js';

function command_parts(command) {
    return set_kinds(command).map((field) => {
        const value = command[field];
        return `${field}: ${typeof value === 'object' ? JSON.stringify(value) : value}`;
    });
}

export function format_rule_summary(rule) {
    const parts = command_parts(rule.command);
    const command_text = parts.length === 0 ? '(no command)' : parts.join(', ');
    const badge = rule.once ? 'once' : 'repeats';
    return `${rule.trigger} \u2192 ${command_text} \u00b7 ${badge}`;
}
