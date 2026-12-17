# Goal/Task Notes

A personal note-taking and task-tracking tool built around a **forest of goals and tasks**, with daily notes, custom note templates, backlinks, and an MCP service so AI models can read and write the user's notes safely.

This is primarily a learning project (cloud architecture in particular), but it is also meant to be genuinely useful day to day. It is currently single-user; multi-user is possible later but not decided.

> **Notes for AI assistants and contributors:** read this whole file before making changes. The "Constraints" and "Design decisions" sections are binding unless the owner says otherwise.

---

## Constraints

- **Clean-room build.** An earlier version of this tool was built on an employer-owned machine. Do **not** reproduce, port, or paste code, structure, schemas, or design docs from that version. Everything here is designed and written from scratch on personal time and equipment. If the owner pastes something that looks like it came from that version, flag it before using it.
- **Cost safety.** Use free or lowest-tier cloud resources. A billing alert must exist before any paid resource is created.
- **Keep it simple first.** Do not add model fields, services, or abstractions until a phase needs them.

## Concepts

### Goals, tasks, subtasks (the forest)
- A **goal** is a root node. Tasks live under goals, and tasks can have subtasks, to any depth.
- Strictly a tree: every task has **exactly one parent**.
- When a task is relevant to more than one thing, the user adds a **backlink** (typically in the task's summary), not a second parent.

### Notes and blocks
A note body is an ordered list of typed **blocks**:
- **Text**: free-form text.
- **Checkbox**: an item to tick off.
- **Item link**: a link to (or copy of) a resource associated with a task.
- More block types are expected; the owner hasn't listed them all yet. Design the block model so new types are easy to add.

### Templates
Templates are custom note outlines. They are stamped into new notes. They define which blocks a note starts with.

### Daily notes
Daily notes query the user's open items and crystallize them into a snapshot of each day. **This is the weakest part of the previous design and is intentionally being reworked. Do not build it until the owner asks.** Open questions: frozen vs. live after creation, and automatic vs. on-open generation.

### Backlinks
- Work across **everything**: goals, tasks, notes, meetings.
- Implemented by stable IDs plus a `links` table (`source_id`, `target_id`), so reverse lookups ("what points at this?") are a single query. Not object pointers.

### Calendar
- Calendar events generate notes (meeting notes for meetings, event notes for personal events).
- Start by loading an `.ics` file. Later, poll a private ICS subscription URL on a schedule (no OAuth needed).

### Kanban
A board view over the same task data, not a separate data store.

### MCP service
Lets a model interact with the user's notes without corrupting data. Rules carried over as requirements:
- Unless specifically asked, the model creates **only tasks**, nothing else.
- An auto-update behavior tells the model to record anything relevant to an open task, and to load a skill that teaches it how to take good notes.
- The point is to let models automatically save useful information for the user.
- Plan: the MCP server is a thin wrapper over the same API, and the server enforces the rules through permission scopes, not just through model instructions.

The deliverables are an MCP server, a skill, and a global-instructions snippet.

---

## Architecture

```
/Shared  Data structures the service sends and clients read (no logic)
/Core    Client library: talks to the API and returns objects (used by the GUI and MCP server)
/Service ASP.NET Core minimal API, domain model, rules and storage
/Gui     WPF desktop client (thin; reaches the API through Core)
/Mcp     Remote MCP server wrapping the API (added in Phase 4)
```

- **Language/stack:** C# / .NET. Azure is the target cloud (chosen for familiarity, not technical necessity).
- **Client:** WPF first. A web client (likely Blazor, reusing Core) comes later. Keep the WPF app thin; rules belong in the service.
- **Storage:** relational. SQLite locally, Azure SQL or Postgres in the cloud. The previous version used XML files with data held in memory; the new version does **not** use XML files for storage.
- **Data flow:** the client loads an outline at boot, fetches each note page when opened, and saves edits as small targeted changes. See [Data flow](#data-flow-notes-as-pages).

### Data model principles
- Every record has a **UUID** primary key (so offline-created items never collide).
- Every record has a **`user_id`** (single-user for now, but keeps multi-user possible).
- Items have a `parent_id` to form the forest.
- Note bodies are a JSON list of typed blocks.
- Backlinks live in a `links` table.
- Include `updated_at` on records for sync.

---

## Roadmap

| Phase | Goal | Notes |
|-------|------|-------|
| 0 | Foundations | Repo on personal GitHub; solution layout; paper data model |
| 1 | Local-first WPF app | Forest, text/checkbox blocks, templates on SQLite. No daily notes yet |
| 2 | First cloud deploy | ASP.NET Core API on Azure App Service or Container Apps; managed DB; single API key auth; billing alert first; CI/CD via GitHub Actions or Azure DevOps |
| 3 | Targeted edits and refresh | Note pages fetched on open; edits sent as small operations; outline refresh; last-write-wins via `updated_at` to start |
| 4 | MCP server | Remote MCP over the API with permission scopes; requires real auth (OAuth, e.g. Entra External ID) |
| 5 | Calendar, kanban, backlink UI, web client | ICS polling, board view, Blazor client |

Daily notes are scheduled after the core is working and the design is revisited with the owner.

## Data flow: notes as pages

The server is the source of truth, and the client treats a note like a page it opens.

1. **Boot:** the client fetches the **outline**: every goal and task with just enough to draw the tree (id, parent id, kind, title, status, due date, `updated_at`, whether it has a note). No note bodies and no summaries.
2. **Open:** clicking a goal or task requests that **page** from the server: its summary and its note (the block list). The client never holds every body at once, and each open shows current data.
3. **Edit:** changes are sent as **targeted edits**, never as a whole-note upload. Examples: set a task's title, set a block's text, insert a block after block X, remove a block, reorder blocks, set done or due date. Block ids (already in the model) make these addressable.
4. **Send timing:** text edits are debounced (sent shortly after typing pauses), not sent per keystroke.

In Phase 1 there is no network, but the same shape applies. `NoteService` should expose `GetOutline()`, `GetPage(id)` and edit operations. The Phase 2 API then exposes those same calls over HTTP, and the MCP server uses them too. Today's `Save(record)` (whole-record write) is a stand-in that will be replaced by targeted edit operations.

Why this shape: block-level edits conflict far less than whole-note writes, a model editing through MCP and the GUI can touch different blocks of one note without clobbering each other, and fetching on open gives a fresh page for free.

## Design decisions (settled)

- Strict one-parent tree; cross-relevance is expressed through backlinks.
- Backlinks use IDs and a links table.
- Relational storage with JSON block bodies, not XML files.
- Outline at boot, note pages fetched on open, edits saved as targeted operations (see Data flow).
- API key auth for single-user first; real auth arrives with the MCP phase.
- MCP safety is enforced server-side.

## Open questions

- Single-user vs. public release (deferred).
- Full list of block types.
- Daily note behavior (frozen vs. live, generation timing).
- Whether templates can pull in live data (e.g. "open tasks for goal X") or are static outlines.
- Which calendar providers to support beyond ICS.
- Conflict handling for sync beyond last-write-wins.
- How the outline stays fresh while the app is open (poll, `updated_since` query, or push), since the MCP server can add tasks behind the GUI's back.
- Whether the summary ships with the outline or with the page (currently: with the page).
- Offline behavior: fetch-on-open means notes not yet opened are unavailable offline unless cached.
- Exact edit-operation set and how block insert position is expressed (after block id vs index).

## Working with the owner

- The owner is an experienced C#/.NET/WPF developer who is **new to cloud architecture**. Explain cloud concepts as they come up, and prefer the simplest managed service that works.
- Ask before expanding scope. Phases are deliberately incremental.
