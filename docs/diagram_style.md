# Style of the Pictures

> **For**: anyone who draws a Mermaid picture in a document of the
> Germio family. The colours come from the STUDIO MeowToon mark.

---

## 1. Brand colours

| No. | Name | Value | Use |
| --- | --- | --- | --- |
| 1 | Orange | `#F7893B` | The border of a node that Claude acts in |
| 2 | Rose | `#DD4656` | The border of a node that the master acts in, or of a no |
| 3 | Dark grey | `#343A4A` | All text, all lines, the border of a plain node |

The colours of the mark are fixed in `X_ロゴ企画.md` of the `documents`
repository. This file only uses them.

---

## 2. Fill colours

| No. | Role | Fill |
| --- | --- | --- |
| 1 | Claude | `#FFE0C2` |
| 2 | Master | `#FBD0D5` |
| 3 | Plain node | `#EEF0F4` |
| 4 | Yes, at a point of choice | `#CFF0D6` |
| 5 | No, at a point of choice | `#FBD0D5` |

---

## 3. Rules for every picture

1. Each picture starts with the same `init` line (section 4), so that
   every type of picture has the same look.
2. A picture never runs wide. A `flowchart` uses `TB`. `LR` is not used.
   Boxes made by `subgraph` are not put side by side.
3. Colour is used where a person has to choose, and for Claude and the
   master. A picture has no key to its colours.
4. A node that says "Claude" is always orange. The colour of Claude does
   not change from one picture to the next.

---

## 4. The `init` line

```text
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
```

This line works for every type of picture: `flowchart`, `sequenceDiagram`,
`mindmap`, `classDiagram`, `stateDiagram-v2`, `pie` and `quadrantChart`.

---

## 5. The `classDef` set for a `flowchart`

```text
classDef claude fill:#FFE0C2,stroke:#F7893B,color:#343A4A
classDef master fill:#FBD0D5,stroke:#DD4656,color:#343A4A
classDef normal fill:#EEF0F4,stroke:#343A4A,color:#343A4A
classDef yes fill:#CFF0D6,stroke:#343A4A,color:#343A4A
classDef no fill:#FBD0D5,stroke:#DD4656,color:#343A4A
```

A node takes a class with `:::`, for example `A["Claude: write"]:::claude`.
A `style` line for one node is not used.

---

## 6. Types that take no node colour

| No. | Type | What is done |
| --- | --- | --- |
| 1 | `sequenceDiagram` | The `init` line only |
| 2 | `mindmap` | The `init` line only |
| 3 | `classDiagram` | The `init` line only |
| 4 | `stateDiagram-v2` | The `init` line only |
| 5 | `pie` | The `init` line only |
| 6 | `quadrantChart` | The `init` line only |

`gantt` is held. It is not changed until the master decides.
