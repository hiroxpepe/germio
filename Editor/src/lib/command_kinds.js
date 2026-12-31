// The names of every command a Rule can hold, the same as the
// properties of `class Command` in Scripts/Model/Data.cs. A test reads
// that file and sets it against this list, so the two cannot drift
// apart. Every part of this tool that asks "which commands are set"
// asks it here, and holds no list of its own.
export const COMMAND_KINDS = [
    'set_flag', 'update_counter', 'update_inventory', 'update_need',
    'request_deed', 'request_transition', 'request_notify',
    'set_persistence', 'record_event', 'request_signal',
    'reset_flags', 'reset_counters', 'reset_inventory', 'reset_history',
];

/**
 * Gives the names of the commands that are set. A null, a false, and a
 * name that Command does not have are not counted: the C# side does
 * nothing for them.
 */
export function set_kinds(command) {
    return COMMAND_KINDS.filter(kind => command[kind] !== undefined && command[kind] !== null && command[kind] !== false);
}
