# INSECTICIDE development instructions

INSECTICIDE is an original insect-themed real-time strategy game inspired by Red Alert 3. Create original assets, factions, units, maps, and presentation.

## Starting and finishing work

- At the beginning of every new session, read these files in order: [AGENTS.md](AGENTS.md), [ROADMAP.md](ROADMAP.md), then [DEVELOPMENT.md](DEVELOPMENT.md).
- Before beginning any new task, summarise your understanding to the user. Cover the current project state, approved scope, and relevant restrictions or verification gaps. Check the actual project when the recorded state matters to the task.
- Implement only the scope the user has approved. Roadmap proposals are ideas for future work.
- Compile and verify each implementation before declaring success. For runtime changes, exercise the feature in Play Mode where possible and check the Unity console. Record what was verified, how it was verified, and anything that could not be verified.
- Update the project documentation after every significant implementation. Record concrete changes, verification results, and unresolved issues in DEVELOPMENT.md. Update ROADMAP.md when milestone or approval status changes.
- Maintain a strict £0 additional expenditure policy.
- At startup, check the latest session checkpoint in DEVELOPMENT.md for unresolved blockers and the exact resume step. Confirm the current state before continuing.

## Development conventions

- Always preserve existing class, method, and variable names unless the user explicitly instructs otherwise. Preserve existing serialized Inspector values and scene references when extending systems.
- Prefer modular, reusable components with clear responsibilities and explicit dependencies. Expose designer-facing tuning through serialized Inspector fields with sensible defaults.
- Keep runtime code independent of Editor-only tooling. Reuse the project's existing input system, packages, and components when they meet the task requirements.
- Use primitive geometry and simple materials until the gameplay systems are established.
- Keep changes scoped to the requested feature and avoid unrelated scene edits, package additions, and project setting changes.
- Keep waypoint routes, perception, and patrol movement separately configurable. Use shared faction materials and per-renderer overrides for temporary unit feedback.
