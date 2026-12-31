// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Concurrent;
using Germio.Model;

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Parses and evaluates condition expressions against a <see cref="State"/> instance.
    /// Delegates to <see cref="ExprLexer"/> and <see cref="ExprParser"/> (recursive-descent AST).
    /// G4: == uses relative error abs(a-b) &lt;= 1e-6 * max(|a|, |b|, 1.0).
    /// Supports AND (&amp;&amp;), OR (||), NOT (!), parentheses, and variable-to-variable comparison.
    /// An empty/null condition always evaluates to true. Invalid expressions return false (backward compat).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class Evaluator {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Fields

        /// <summary>
        /// Each condition is read one time, and its tree is kept, so a signal in the middle of a play makes no memory. Null is a condition that is not right.
        /// </summary>
        static readonly ConcurrentDictionary<string, ExprAST?> READ_CONDITIONS = new ConcurrentDictionary<string, ExprAST?>();

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// Says if a condition was read before.
        /// </summary>
        public static bool IsRead(string condition) { return READ_CONDITIONS.ContainsKey(key: condition); }

        /// <summary>
        /// Reads a condition ahead, so that the first signal that asks it makes no memory.
        /// </summary>
        /// <param name="condition">The condition. An empty one is left out.</param>
        public static void ReadAhead(string? condition) {
            if (!string.IsNullOrWhiteSpace(condition)) { treeOf(condition: condition!); }
        }

        /// <summary>
        /// Evaluates the given condition expression against the provided state.
        /// </summary>
        /// <param name="condition">Condition string, e.g. "counters.score >= 100".</param>
        /// <param name="state">The current State to evaluate against.</param>
        /// <returns>True if the condition is satisfied or is null/empty; false on parse error.</returns>
        public static bool Evaluate(string? condition, State state) {
            return Evaluate(condition: condition, state: state, history: null);
        }

        /// <summary>
        /// Evaluates the given condition expression against the provided state and optional history.
        /// Supports history.* function calls when history is provided.
        /// </summary>
        /// <param name="condition">Condition string, e.g. "history.count(kind=boss_defeated) >= 1".</param>
        /// <param name="state">The current State to evaluate against.</param>
        /// <param name="history">Optional history context for history.* function evaluation.</param>
        /// <returns>True if the condition is satisfied or is null/empty; false on parse error.</returns>
        public static bool Evaluate(string? condition, State state, History? history) {
            if (string.IsNullOrWhiteSpace(condition)) { return true; }
            // Backward-compatible: unknown or invalid expressions return false.
            ExprAST? ast = treeOf(condition: condition);
            if (ast == null) { return false; }
            try {
                // If history is provided, use the history-aware evaluator
                if (history != null) {
                    return evaluateWithHistory(ast: ast, state: state, history: history);
                }

                return ast.Evaluate(state: state);
            } catch (InvalidOperationException) {
                // Backward-compatible: history nodes evaluated without history context return false.
                return false;
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>
        /// Gives the tree of a condition. It is made the first time only.
        /// </summary>
        static ExprAST? treeOf(string condition) {
            if (!READ_CONDITIONS.TryGetValue(key: condition, value: out ExprAST? ast)) {
                ast = readOne(condition: condition);
                READ_CONDITIONS[condition] = ast;
            }
            return ast;
        }

        /// <summary>
        /// Makes the tree of a condition. Null when it is not right.
        /// </summary>
        static ExprAST? readOne(string condition) {
            try {
                return ExprParser.Parse(tokens: ExprLexer.Tokenize(source: condition));
            } catch (ExprParseException) {
                return null;
            }
        }

        /// <summary>
        /// Evaluates an AST tree with history context available. Each node goes this one way, so a history call means the same wherever it stands.
        /// </summary>
        static bool evaluateWithHistory(ExprAST ast, State state, History history) {
            return ast switch {
                HistoryCountNode node => evaluateHistoryCount(node: node, history: history) > 0,
                HistoryHasNode node => evaluateHistoryHas(node: node, history: history),
                HistoryLastNode node => isLastThere(node: node, history: history),
                HistoryTimeSinceNode node => evaluateHistoryTimeSince(node: node, history: history) >= 0,
                HistorySessionCountNode node => evaluateHistorySessionCount(state: state) >= 0,
                HistoryTotalPlayTimeNode node => evaluateHistoryTotalPlayTime(state: state) >= 0,
                GenericComparisonNode comp_node => evaluateGenericComparison(node: comp_node, state: state, history: history),
                AndNode and_node => evaluateWithHistory(ast: and_node.Left, state: state, history: history) && evaluateWithHistory(ast: and_node.Right, state: state, history: history),
                OrNode or_node => evaluateWithHistory(ast: or_node.Left, state: state, history: history) || evaluateWithHistory(ast: or_node.Right, state: state, history: history),
                NotNode not_node => !evaluateWithHistory(ast: not_node.Operand, state: state, history: history),
                _ => ast.Evaluate(state: state)
            };
        }

        /// <summary>
        /// Evaluates history.count(kind=..., target_id=...).
        /// Returns the count of matching history entries.
        /// </summary>
        static int evaluateHistoryCount(HistoryCountNode node, History history) {
            int count = 0;
            foreach (var entry in history.entries) {
                if (entry.kind == node.Kind) {
                    if (node.TargetID == null || entry.target_id == node.TargetID) {
                        count++;
                    }
                }
            }
            return count;
        }

        /// <summary>
        /// Evaluates history.has(kind=..., target_id=...).
        /// Returns true if a matching history entry exists.
        /// </summary>
        static bool evaluateHistoryHas(HistoryHasNode node, History history) {
            foreach (var entry in history.entries) {
                if (entry.kind == node.Kind) {
                    if (node.TargetID == null || entry.target_id == node.TargetID) {
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// Finds the last entry for history.last(kind=..., target_id=...), or null.
        /// </summary>
        static HistoryEntry? findLast(HistoryLastNode node, History history) {
            for (int i = history.entries.Count - 1; i >= 0; i--) {
                HistoryEntry entry = history.entries[i];
                if (entry.kind == node.Kind && (node.TargetID == null || entry.target_id == node.TargetID)) { return entry; }
            }
            return null;
        }

        /// <summary>
        /// Evaluates history.last(...).property with nothing beside it: true when the last entry is there and has that property.
        /// </summary>
        static bool isLastThere(HistoryLastNode node, History history) {
            HistoryEntry? last = findLast(node: node, history: history);
            return node.Property switch {
                "target_id" => !string.IsNullOrEmpty(value: last?.target_id),
                "timestamp" => last != null,
                _           => false
            };
        }

        /// <summary>
        /// Evaluates history.time_since(kind=..., target_id=...).
        /// Returns the timestamp of the last matching entry, or 0 if none found.
        /// </summary>
        static float evaluateHistoryTimeSince(HistoryTimeSinceNode node, History history) {
            float last_time = 0.0f;
            foreach (var entry in history.entries) {
                if (entry.kind == node.Kind) {
                    if (node.TargetID == null || entry.target_id == node.TargetID) {
                        last_time = entry.timestamp;
                    }
                }
            }
            return last_time;
        }

        /// <summary>
        /// Evaluates history.session_count().
        /// Returns the session count from the state counters.
        /// </summary>
        static int evaluateHistorySessionCount(State state) {
            if (state.counters.TryGetValue(key: "_session_count", out float value)) {
                return (int)value;
            }
            return 0;
        }

        /// <summary>
        /// Evaluates history.total_play_time().
        /// Returns the total play time from the state counters.
        /// </summary>
        static float evaluateHistoryTotalPlayTime(State state) {
            if (state.counters.TryGetValue(key: "_total_play_time", out float value)) {
                return value;
            }
            return 0.0f;
        }

        /// <summary>
        /// Evaluates a generic comparison node (history node op literal/accessor).
        /// </summary>
        static bool evaluateGenericComparison(GenericComparisonNode node, State state, History history) {
            double left_num = 0;
            // Evaluate left side with history context
            if (node.Left is HistoryCountNode count_node) {
                left_num = evaluateHistoryCount(node: count_node, history: history);
            } else if (node.Left is HistoryTimeSinceNode time_node) {
                left_num = evaluateHistoryTimeSince(node: time_node, history: history);
            } else if (node.Left is HistorySessionCountNode) {
                left_num = evaluateHistorySessionCount(state: state);
            } else if (node.Left is HistoryTotalPlayTimeNode) {
                left_num = evaluateHistoryTotalPlayTime(state: state);
            } else if (node.Left is HistoryLastNode { Property: "timestamp" } last_node) {
                left_num = findLast(node: last_node, history: history)?.timestamp ?? 0f;
            } else {
                throw new InvalidOperationException($"Unsupported left operand type: {node.Left.GetType().Name}");
            }

            // Evaluate right side
            double right_num = node.Right.GetNumeric(state: state);

            return node.Op switch {
                "==" => relativeEqual(left_value: left_num, right_value: right_num),
                "!=" => !relativeEqual(left_value: left_num, right_value: right_num),
                ">" => left_num > right_num,
                "<" => left_num < right_num,
                ">=" => left_num >= right_num || relativeEqual(left_value: left_num, right_value: right_num),
                "<=" => left_num <= right_num || relativeEqual(left_value: left_num, right_value: right_num),
                _ => throw new InvalidOperationException($"Unknown operator: {node.Op}")
            };
        }

        /// <summary>
        /// G4 relative-error equality: |a-b| <= eps * max(|a|, |b|, 1.0)
        /// </summary>
        static bool relativeEqual(double left_value, double right_value) {
            const double EPSILON = 1e-6;
            if (double.IsNaN(left_value) || double.IsNaN(right_value)) { return false; }
            if (double.IsInfinity(left_value) || double.IsInfinity(right_value)) { return left_value == right_value; }
            double diff = Math.Abs(left_value - right_value);
            double scale = Math.Max(Math.Max(Math.Abs(left_value), Math.Abs(right_value)), 1.0);
            return diff <= EPSILON * scale;
        }
    }
}