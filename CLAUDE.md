# Instructions

Read `README.md` first. Its "Constraints" and "Design decisions" sections are binding unless the owner says otherwise.

## Project layout

- `Core/` — models, services, and storage abstractions (`NoteTaker.Core`). No UI dependencies.
- `Gui/` — WPF app (`NoteTakerGui`) with MVVM view models under `Gui/ViewModels/`.

## Code style (C#)

- **Never use `var`.** Always declare the explicit type, e.g. `List<Note> notes = new List<Note>();` or `Note note = store.Get(id);`. This applies to locals, `foreach` loops, `using` declarations, and lambdas' out variables.
- Prefer target-typed `new()` where the type is already stated on the left, e.g. `List<Note> notes = new();`.
- Keep it simple: don't add fields, services, or abstractions until a phase needs them.
