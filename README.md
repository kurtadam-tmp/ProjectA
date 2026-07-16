# Project Vision

ProjectA is a commercial-quality mobile hero collector RPG.
The project targets Android first and is built for clear iteration,
readable code, and a reliable player experience.
The repository should remain easy for both humans and AI agents to understand.

# Tech Stack

- Unity 6 (`6000.5.4f1`)
- Universal Render Pipeline 2D
- C#
- Android first
- Git
- VS Code
- Codex Agent

# Repository Structure

```text
Assets/          Game assets, scenes, prefabs, settings, and scripts
Packages/        Unity package manifest and lock file
ProjectSettings/ Unity project configuration
AGENTS.md        Operating manual for AI agents
ARCHITECTURE.md  Architecture documentation
GAME_DESIGN.md   Game design documentation
ROADMAP.md       Project roadmap
```

# Development Workflow

```text
ChatGPT → Codex → Unity → Git
```

1. Use ChatGPT to clarify the requirement and define the intended result.
2. Use Codex to inspect the repository, plan the smallest change, and implement it.
3. Use Unity to open, test, and visually verify the project.
4. Use Git to review the diff and commit the completed change.

# Branch Strategy

- `main`: Stable, reviewable project state.
- `develop`: Active integration branch for completed work before it reaches `main`.
- Create focused branches from `develop` for individual tasks or fixes.
- Merge into `main` only after the change has been verified.

# Rules for Committing

- Make small, focused commits.
- Keep one feature, fix, or documentation change per commit.
- Review the diff before committing.
- Do not commit generated files, local caches, or build output.
- Do not include unrelated file changes.
- Use a concise imperative commit message that explains the change.
