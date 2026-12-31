// Converts between germio's own Command shape (only the fields a rule
// actually uses are present at all) and a flat "form state" shape a
// checklist-style form can bind to directly (every kind always
// present, each with its own enabled flag). This lets more than one
// command kind be turned on for the same Rule at once — the real
// Command shape already allows this; only the earlier single-picker
// form could not express it.

function blank_flag() { return { enabled: false }; }

export function blank_form_state() {
    return {
        set_flag: { enabled: false, key: '', value: false },
        update_counter: { enabled: false, key: '', from: '', delta: 0, op: 'Add' },
        update_inventory: { enabled: false, key: '', delta: 0 },
        request_transition: { enabled: false, value: '' },
        request_notify: { enabled: false, value: '' },
        set_persistence: { enabled: false, key: '', value: '' },
        record_event: { enabled: false, kind: '', target_id: '' },
        request_signal: { enabled: false, id: '', after: 0 },
        reset_flags: blank_flag(),
        reset_counters: blank_flag(),
        reset_inventory: blank_flag(),
        reset_history: blank_flag(),
        kept: {},
    };
}

// Every kind that has a form. What a command holds beside these goes
// into `kept` as it is, so that a save never drops it.
const FORM_KINDS = Object.keys(blank_form_state()).filter(kind => kind !== 'kept');

// The names of CounterOp in Data.cs. The game reads them in small letters too.
export const OP_NAMES = ['Add', 'Sub', 'Set'];

function op_name(op) {
    return OP_NAMES.find(name => name.toLowerCase() === String(op).toLowerCase()) ?? 'Add';
}

export function command_to_form_state(command) {
    const state = blank_form_state();
    state.kept = Object.fromEntries(Object.entries(command).filter(([kind]) => !FORM_KINDS.includes(kind)));
    if (command.set_flag) {
        state.set_flag = { enabled: true, key: command.set_flag.key, value: command.set_flag.value };
    }
    if (command.update_counter) {
        const { key, from, delta, op } = command.update_counter;
        state.update_counter = { enabled: true, key, from: from ?? '', delta: delta ?? 0, op: op_name(op) };
    }
    if (command.update_inventory) {
        state.update_inventory = { enabled: true, ...command.update_inventory };
    }
    if (command.request_transition !== undefined && command.request_transition !== null) {
        state.request_transition = { enabled: true, value: command.request_transition };
    }
    if (command.request_notify !== undefined && command.request_notify !== null) {
        state.request_notify = { enabled: true, value: command.request_notify };
    }
    if (command.set_persistence) {
        state.set_persistence = { enabled: true, ...command.set_persistence };
    }
    if (command.record_event) {
        state.record_event = { enabled: true, ...command.record_event };
    }
    if (command.request_signal) {
        state.request_signal = { ...state.request_signal, ...command.request_signal, enabled: true };
    }
    if (command.reset_flags) state.reset_flags = { enabled: true };
    if (command.reset_counters) state.reset_counters = { enabled: true };
    if (command.reset_inventory) state.reset_inventory = { enabled: true };
    if (command.reset_history) state.reset_history = { enabled: true };
    return state;
}

export function form_state_to_command(state) {
    const command = {};
    if (state.set_flag.enabled) {
        command.set_flag = { key: state.set_flag.key, value: state.set_flag.value };
    }
    if (state.update_counter.enabled) {
        command.update_counter = {
            key: state.update_counter.key, ...(state.update_counter.from ? { from: state.update_counter.from } : {}), delta: state.update_counter.delta, op: state.update_counter.op,
        };
    }
    if (state.update_inventory.enabled) {
        command.update_inventory = { key: state.update_inventory.key, delta: state.update_inventory.delta };
    }
    if (state.request_transition.enabled) {
        command.request_transition = state.request_transition.value;
    }
    if (state.request_notify.enabled) {
        command.request_notify = state.request_notify.value;
    }
    if (state.set_persistence.enabled) {
        command.set_persistence = { key: state.set_persistence.key, value: state.set_persistence.value };
    }
    if (state.record_event.enabled) {
        command.record_event = { kind: state.record_event.kind, target_id: state.record_event.target_id };
    }
    if (state.request_signal.enabled) {
        command.request_signal = { id: state.request_signal.id, after: state.request_signal.after };
    }
    if (state.reset_flags.enabled) command.reset_flags = true;
    if (state.reset_counters.enabled) command.reset_counters = true;
    if (state.reset_inventory.enabled) command.reset_inventory = true;
    if (state.reset_history.enabled) command.reset_history = true;
    return { ...command, ...state.kept };
}
