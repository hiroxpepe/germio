// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using Germio.Model;

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Executes a Command against the game state via a Store.
    /// Stateless: all state mutation happens through the store.
    /// Calls store.MarkDirty() once per Execute call only when at least one mutation occurred.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class Executor {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// Executes the given command, mutating state through the provided store.
        /// No-op if all command fields are null.
        /// </summary>
        /// <param name="command">The command to execute.</param>
        /// <param name="store">The Store that owns the mutable State.</param>
        public static void Execute(Command command, Store store) {
            bool mutated = false;

            if (command.set_flag != null) {
                store.Scenario.initial_state.flags[command.set_flag.key] = command.set_flag.value;
                mutated = true;
            }

            if (command.update_counter != null) {
                var uc = command.update_counter;
                float current = store.Scenario.initial_state.counters.TryGetValue(uc.key, out float v) ? v : 0f;
                float delta = uc.from == null ? uc.delta : uc.delta * KeptValues.NumberOf(name: uc.from, state: store.Scenario.initial_state);
                store.Scenario.initial_state.counters[uc.key] = uc.op switch {
                    CounterOp.Sub => current - delta,
                    CounterOp.Set => delta,
                    _             => current + delta  // CounterOp.Add (default)
                };
                mutated = true;
            }

            if (command.update_inventory != null) {
                var ui = command.update_inventory;
                int current = store.Scenario.initial_state.inventory.TryGetValue(ui.key, out int v) ? v : 0;
                int next    = current + ui.delta;
                if (next <= 0) {
                    store.Scenario.initial_state.inventory.Remove(ui.key);
                } else {
                    store.Scenario.initial_state.inventory[ui.key] = next;
                }
                mutated = true;
            }

            // request_notify changes no saved state (it is a one-instant
            // signal to the presentation layer, not a state mutation), so
            // it never sets `mutated` on its own. It must fire BEFORE
            // request_transition: a scene transition unloads the current
            // scene synchronously, destroying whatever listens for the
            // notify (e.g. NoticeSystem) before it could ever receive it.
            if (command.request_notify != null) {
                store.RequestNotify(notify_id: command.request_notify);
            }

            // update_need changes no saved state here: germio holds no Needs at
            // all. It fires one event for each entry, and modio is what hears
            // them and calls animo's own Affect. A list, always, since a single
            // arrival may quiet more than one want.
            if (command.update_need != null) {
                foreach (var need in command.update_need) {
                    store.RequestNeed(key: need.key, delta: need.delta);
                }
            }

            // It is only put down here. The store sends it when all rules of this signal are done, or when its time has come.
            if (command.request_signal != null) {
                store.RequestSignal(id: command.request_signal.id, after: command.request_signal.after);
            }

            // request_deed changes no saved state here either: it hands the deed
            // out and stops. The Command held inside it does NOT run now — modio
            // runs that, and only where the deed truly lands.
            if (command.request_deed != null) {
                store.RequestDeedStart(deed: command.request_deed);
            }

            if (command.request_transition != null) {
                store.RequestTransition(target_id: command.request_transition);
                mutated = true;
            }

            if (command.set_persistence != null) {
                store.Scenario.initial_state.persistence[command.set_persistence.key] = command.set_persistence.value;
                mutated = true;
            }

            // Before record_event, so that a new game may write down its own start.
            if (command.reset_history) {
                store.ClearHistory();
                mutated = true;
            }

            if (command.record_event != null) {
                store.RecordHistoryEvent(
                    kind: command.record_event.kind,
                    target_id: command.record_event.target_id
                );
                mutated = true;
            }

            // Reset commands (Phase 5.8 v2 fix6 extension).
            // Typically used with trigger="_on_enter_node" on title/menu nodes
            // to start a fresh session.
            if (command.reset_flags) {
                store.Scenario.initial_state.flags.Clear();
                mutated = true;
            }

            if (command.reset_counters) {
                store.Scenario.initial_state.counters.Clear();
                mutated = true;
            }

            if (command.reset_inventory) {
                store.Scenario.initial_state.inventory.Clear();
                mutated = true;
            }

            if (mutated) { store.MarkDirty(); }
        }
    }
}