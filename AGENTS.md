# Project Guidelines

Read this file before making any changes. These guidelines apply to all code and project work.

NOTE: **ALL** committed and proposed changes MUST be reviewed by a human developer. AI agents are entirely forbidden from performing commits or pushes.

## Core principles

- Keep it simple. Prefer the smallest change that solves the stated problem.
- Preserve what exists. The current systems work and are already in use. Understand their behaviour before changing them; do not redesign or rewrite them without a concrete reason.
- Avoid speculative architecture. Do not add abstractions, interfaces, base classes, managers, event buses, dependency injection, frameworks, or general-purpose systems merely for hypothetical future needs.
- Inspector-friendly by default. Prefer serialized fields, components, and UnityEvents for authored behaviour. Do not replace straightforward Inspector workflows with additional code without a clear benefit.
- Keep systems independent. Do not introduce references to optional systems or packages. Connect systems through existing public methods and UnityEvents where practical. Add glue code only when it solves a real, repeated need.
- Allow bespoke solutions. Do not force scenes, controllers, or gameplay features into a shared implementation or abstraction. A one-off solution is acceptable when it is the simplest correct solution.
- Avoid unnecessary dependencies. Do not add packages, plugins, assembly definitions, or other project infrastructure unless specifically requested or demonstrably necessary.

## Before changing code

- Inspect the relevant scripts, assets, and their existing usage.
- Identify the specific problem and the behaviour that must be preserved.
- Follow the project's existing conventions and Unity/C# version.
- Make only changes directly relevant to the request. Do not perform unrelated cleanup or formatting.

## Compatibility and testing

- Treat serialized fields, ScriptableObject data, asset GUIDs, scene and prefab references, and UnityEvent-bound methods as existing dependencies.
- Do not rename, move, or remove scripts, fields, assets, or public callback methods without checking their references and addressing any migration required.
- Test the affected behaviour and relevant existing workflows. Add or update regression tests when appropriate; do not introduce a testing framework solely for a small change.
- Do not claim that something was tested unless it was actually tested. State any relevant tests that could not be run.

## Communication

- Ask for clarification only when an essential requirement cannot be determined from the project or request.
- Briefly explain the change, its reason, and its impact. Mention assumptions, compatibility concerns, and tests performed where relevant.
- Do not expand the scope of the task or propose unrelated improvements.
- If communicating or planning with a user, propose only the minimum contextual diff rather than a copy-paste full-file replacement.

## Code styling

- Never change existing code styling on unrelated portions of the code, especially if the functional difference is minimal or non-existent.
- Comments are forbidden unless strictly necessary. Keep them short and avoid extra styling such as `== SECTION HEADERS ==` and such. Comments should be on a separate line from the code to avoid whitespace.
- Prefer early returns to nesting.
- Naming
  - Prefer simplicity and clarity to brevity
  - Private fields: `camelCase`
  - Public fields: `PascalCase`
  - Static fields: `CAPITAL_SNAKE`

The convention is true Allman bracing in accordance with VS IDE0011.
Prefer
```
keyword (clause)
{
    action;
}
```
over any of the following
```
keyword (clause) action;
keyword (clause)
    action;
keyword (clause) { action; }
```
