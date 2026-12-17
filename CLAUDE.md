# Instructions

Read `README.md` first. Its "Constraints" and "Design decisions" sections are binding unless the owner says otherwise.

## Project layout

- `Shared/` — data structures the service sends and clients read (`NoteTaker.Shared`). No logic.
- `Core/` — client library (`NoteTaker.Core`): connects to the service and returns objects for the client to use. Used by the WPF app and (later) the MCP server. No server logic, no UI dependencies.
- `Service/` — ASP.NET Core minimal API (`NoteTaker.Service`) and all server-side logic (rules, domain model, storage), net10.0, on `http://localhost:5080`. `GET /outline` and `GET /pages/{id}` return JSON (snake_case, see `Shared/PageJson.cs`). The same code is what gets deployed to the cloud later.
- `Gui/` — WPF app (`NoteTakerGui`) with MVVM view models under `Gui/ViewModels/`. Reaches the service through `Core`.

## Code style (C#)

- **Never use `var`.** Always declare the explicit type, e.g. `List<Note> notes = new List<Note>();` or `Note note = store.Get(id);`. This applies to locals, `foreach` loops, `using` declarations, and lambdas' out variables.
- Prefer target-typed `new()` where the type is already stated on the left, e.g. `List<Note> notes = new();`.
- Keep it simple: don't add fields, services, or abstractions until a phase needs them.
