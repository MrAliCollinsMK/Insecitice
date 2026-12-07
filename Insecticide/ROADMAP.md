# INSECTICIDE roadmap

INSECTICIDE aims to become a playable, original insect-themed RTS inspired by Red Alert 3. The target is a skirmish where players command insect units, build and sustain a base, and compete against an opposing AI. Establish and test the gameplay loop with primitives before replacing them with original art.

## Completed and verified

- Verified the Windows Unity CLI and Pipeline connection to the live Editor.
- Saved the first prototype with a 100 × 100 map, two coloured HQs, and an elevated view.
- Implemented and Play Mode tested smooth RTS camera movement, keyboard orbit, wheel zoom, and configurable limits.
- Established persistent project instructions, a development record, and this roadmap.
- Implemented six autonomous prototype patrols with faction-aware sight, obstacle occlusion, and alert feedback. Play Mode verified natural alert and resumption on the south route.
- Completed the clean project handover with the prototype saved, the Editor in Edit Mode, and compilation verified.

## Approved implementation tasks

No implementation tasks are approved at handover. Begin a proposed milestone only when the user authorizes its scope.

## Proposed features and outstanding improvements

| Milestone | Proposed outcome |
|---|---|
| Camera refinement | Improve mouse-driven RTS camera rotation with drag orbit. Evaluate sensitivity, button bindings, and interaction with selection and orders. |
| Prototype verification | Visually inspect the patrol Gizmos and check camera feel with physical keyboard and mouse input. |
| Unit selection | Select individual units and groups, with visible selection feedback and a drag-box. |
| Unit movement | Issue move orders and navigate around obstacles. Develop group movement after single-unit orders work. |
| Autonomous NPC extensions | Explore local behaviours beyond the completed patrol prototype, such as idling, roaming, or carrying out assigned jobs. |
| Economy | Gather, deliver, store, and spend resources. Display resource totals. |
| Construction | Preview placement, validate terrain and occupancy, deduct costs, and complete buildings. |
| Production | Queue and spawn units from buildings and send them to rally points. |
| Combat | Add targeting, attacks, health, and destruction. Define how a skirmish ends. |
| Fog of war | Track current visibility and explored terrain per faction and apply visibility to enemy information. |
| Skirmish AI | Build an opponent that can gather, construct, produce, scout, defend, and attack using the same gameplay rules as the player. |

Milestone order and mechanics are provisional. Record approved scope here and implementation evidence in [DEVELOPMENT.md](DEVELOPMENT.md) as work progresses.
