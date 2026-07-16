# Mission

This repository is the foundation for a commercial-quality mobile hero collector RPG. The objective is to ship a reliable, maintainable, commercially viable mobile game—not to learn Unity. Every change should move the project toward production, preserve the ability to iterate quickly, and protect the player experience.

# Development Philosophy

- **AI First Development:** Treat AI agents as active engineering collaborators. Give agents clear constraints, inspect their work, and keep the repository understandable to both humans and agents.
- **Small incremental tasks:** Make changes in the smallest useful slices. Keep each change easy to review, test, revert, and explain.
- **Production ready code:** Code must be complete, robust, testable, and suitable for a shipped product. Do not trade long-term quality for a quick prototype unless explicitly requested.
- **Mobile first:** Design for Android constraints, including performance, memory, battery, touch input, intermittent connectivity, device variation, and small screens.
- **Readability over cleverness:** Prefer obvious, explicit code over compressed or surprising solutions.
- **Composition over inheritance:** Build behavior from focused components and collaborators. Use inheritance only when the relationship is stable, clear, and genuinely useful.
- **Data Driven architecture:** Keep tunable game data separate from behavior. Prefer assets and serialized configuration for content that designers or live-operations teams may need to change.
- **SOLID:** Apply the principles pragmatically to keep responsibilities focused, dependencies replaceable, and systems open to extension.
- **KISS:** Choose the simplest design that satisfies the current requirement.
- **DRY:** Maintain one authoritative implementation for each rule, while avoiding premature abstractions that make code harder to understand.
- **YAGNI:** Do not build speculative systems, extension points, or abstractions before they are required.

# Unity Rules

## ScriptableObjects

Use `ScriptableObject` assets for shared, serialized, data-driven configuration such as hero definitions, abilities, economy values, balance settings, and content catalogs. Keep runtime mutable state out of authoring assets unless the asset is explicitly a shared runtime singleton. Treat asset references as dependencies, validate required fields, and avoid putting gameplay behavior that depends on scene-specific state in data assets.

## MonoBehaviours

Use `MonoBehaviour` only when a type must participate in the Unity lifecycle, exist as a scene or prefab component, receive Unity callbacks, or bridge a Unity object to plain C# logic. Keep components small and focused. Prefer plain C# classes for domain rules, calculations, services, and state that do not need Unity lifecycle behavior. Avoid hidden work in `Awake` and `Start`; make initialization order and dependencies explicit.

## Prefabs

Use prefabs for reusable configured GameObjects and visual or interactive compositions. Keep prefab hierarchies purposeful, minimize unnecessary components, and store shared configuration in ScriptableObjects. Changes to a prefab must be intentional because they affect every instance. Do not use scene overrides as an accidental substitute for a reusable prefab change.

## Scenes

Keep scenes small, purposeful, and loadable in isolation when practical. Use scenes for composition, bootstrapping, and environment-specific objects—not as the primary storage location for reusable game data. Avoid hidden cross-scene dependencies, unexplained execution-order assumptions, and unnecessary objects in the initial scene. Keep required scenes and their build configuration documented and reviewable.

## Resources

Do not use `Resources` for general content loading or as a global service locator. It creates implicit dependencies and can increase build and memory costs. Existing use must remain deliberate and documented; new use requires a clear justification.

## Addressables (future)

Plan future content delivery around Addressables for remotely managed, downloadable, or memory-sensitive content. Keep asset references and loading boundaries explicit, release handles correctly, and design loading/failure behavior before adopting the system. Do not introduce Addressables speculatively or mix loading strategies without documenting ownership and lifecycle.

# Folder Structure

The repository root contains Unity project folders and project documentation. `Assets/` is the source tree for game content and code; `Packages/` defines Unity package dependencies; and `ProjectSettings/` contains project-wide Unity settings. These three Unity folders are source-controlled and must not be ignored.

Organize `Assets/` by responsibility and feature rather than by file type alone. Use a consistent structure such as:

```text
Assets/
  _Project/
    Art/
    Audio/
    Code/
      Runtime/
      Editor/
      Tests/
    Data/
    Prefabs/
    Scenes/
    UI/
  ThirdParty/
```

Feature-specific assets may be grouped together when that improves ownership and discoverability. Keep editor-only code under an `Editor/` folder or assembly, tests near their relevant scope, and third-party content isolated from project-owned content. Unity-generated folders such as `Library/`, `Temp/`, `Obj/`, `Logs/`, and build output folders are local artifacts and are not source code.

# Coding Standards

## Namespaces

Use a project-root namespace for project-owned C# code, followed by a meaningful domain or feature namespace. Keep namespaces aligned with the folder and assembly structure. Do not place project code in the global namespace. Keep editor and test namespaces distinct where useful.

## Naming

Use PascalCase for namespaces, types, methods, properties, and public constants. Use camelCase for private fields, parameters, and local variables. Use descriptive names rather than abbreviations. Name booleans as predicates such as `isReady`, `hasReward`, or `canLoad`. Use one clear type per file and match the file name to the primary type.

## Folder layout

Keep runtime code, editor tooling, tests, data, prefabs, scenes, and third-party content in their appropriate folders. Mirror namespaces and folder boundaries where possible. Avoid dumping unrelated files into broad catch-all folders.

## Comments

Write code that explains itself through names and structure. Comments should explain intent, invariants, constraints, or non-obvious tradeoffs—not restate the code. Update comments when behavior changes. Do not use comments to justify broken, incomplete, or duplicated code.

## XML docs

Use XML documentation for public APIs, reusable systems, and types whose behavior or contracts are not obvious. Document important parameters, return values, exceptions, lifecycle requirements, and ownership. Do not add noisy documentation that merely repeats a member name.

## Nullability

Treat nullability as a design concern. Make required references explicit, validate serialized dependencies at the boundary, and fail early with actionable errors. Prefer non-null state after initialization and avoid null-forgiving operators unless the initialization guarantee is clear and documented. Follow the nullability configuration already established by the project.

## Serialization

Serialize only intentional Unity-facing state. Preserve serialized field names when changing code; use migration attributes when a rename is required. Prefer private serialized fields with controlled access over public mutable fields. Do not serialize transient, derived, service, or scene-specific runtime state. Validate serialized data before use.

# Git Workflow

- Keep commits small and focused.
- Make one feature, fix, or documentation change per commit.
- Never modify unrelated files.
- Review the diff before committing and confirm generated files and local artifacts are not included.
- Preserve existing user changes; do not reset, discard, or reformat unrelated work.

# Agent Workflow

## Before modifying code

1. **Inspect:** Read the relevant files, project structure, existing conventions, and current Git status. Identify dependencies and adjacent systems before proposing a change.
2. **Plan:** Define the smallest implementation that satisfies the request, the files it will touch, and how it will be verified.
3. **Explain:** State the intended change, assumptions, risks, and verification approach before making modifications when collaboration or review is needed.

## After modifying

1. **Summarize:** Explain what changed and why.
2. **List files:** Identify every modified or created file explicitly.
3. **Mention risks:** Report tests run, tests not run, known limitations, migration concerns, performance considerations, and any follow-up work.

Agents must keep changes within the requested scope. If the task says to modify one file, do not “clean up” or reformat any other file.

# Restrictions

Never:

- create placeholder code;
- leave `TODO`s unless requested;
- create dead code;
- duplicate logic; or
- generate unnecessary `MonoBehaviour`s.

Only modify files explicitly in scope for the task. For this operating manual task, the only permitted modification is `AGENTS.md`.
