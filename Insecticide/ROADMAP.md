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

CP01 through CP05 are approved for sequential implementation. Other proposed milestones await approval.

| Checkpoint | Scope | Status |
|---|---|---|
| CP01 | Shared ScriptableObject definitions for units, buildings, weapons, factions and resources | Implemented, isolated compile passed |
| CP02 | Player identity, factions, teams, relationships and entity registration | Implemented, isolated compile passed |
| CP03 | Health, armour, damage types, healing and death events | Implemented, isolated compile passed |
| CP04 | Single-click selection, drag-box selection, multi-selection and indicators | Implemented, isolated compile passed |
| CP05 | Ground navigation, destinations, rotation and stopping | Implemented, isolated compile passed |

See [DEVELOPMENT.md](DEVELOPMENT.md) for dependencies, setup, validation and resume steps.

This session closed with CP01–CP05 implemented and isolated compilation verified. Full Unity batch compilation is blocked by missing companion code for `WaspEnemy.cs`, and runtime validation remains pending. The next session starts by locating the original Wasp companion source or a compatible assembly, restoring its dependencies, and rerunning the batch compile. CP06 has not started.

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
