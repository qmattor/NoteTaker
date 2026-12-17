using System.Text.Json.Serialization;

namespace NoteTaker.Shared;

// The structures the service sends and its clients read. Data only: the rules live in Core.

/// <summary>Common fields on every stored record.</summary>
public abstract class Record
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public void Touch() => UpdatedAt = DateTime.UtcNow;
}

public enum ItemStatus
{
    Open,
    Done,
}

/// <summary>
/// A note whose body is an ordered list of typed blocks. Notes have no parent;
/// they are tied to goals/tasks through Links.
/// </summary>
public class Note : Record
{
    public string Title { get; set; } = "";
    public List<Block> Blocks { get; set; } = new();   // stored as JSON
}

// ---------------------------------------------------------------------------
// Blocks. Add a new block type by adding a subclass and one JsonDerivedType line.
// ---------------------------------------------------------------------------

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(TextBlock), "text")]
[JsonDerivedType(typeof(CheckboxBlock), "checkbox")]
[JsonDerivedType(typeof(ItemLinkBlock), "item_link")]
public abstract class Block
{
    public Guid Id { get; set; } = Guid.NewGuid();   // stable id so blocks can be edited/synced individually
}

public class TextBlock : Block
{
    public string Text { get; set; } = "";
}

public class CheckboxBlock : Block
{
    public string Text { get; set; } = "";
    public bool IsChecked { get; set; }
}

/// <summary>A link to (or copy of) a resource associated with a task.</summary>
public class ItemLinkBlock : Block
{
    public string Label { get; set; } = "";
    public string Target { get; set; } = "";         // URL, file path, etc.
}
