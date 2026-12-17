namespace NoteTaker.Shared;

/// <summary>One row of the outline: just enough to draw the tree. No summaries or note bodies.</summary>
public record OutlineItem(
    Guid Id,
    Guid? ParentId,
    string Kind,            // "goal" or "task"
    string Title,
    ItemStatus Status,
    DateOnly? DueDate,
    DateTime UpdatedAt,
    bool HasNote);

/// <summary>What opening a goal or task shows: its summary and its note (if any).</summary>
public record Page(
    Guid Id,
    string Title,
    string Summary,
    Note? Note);
