using Godot;

/// <summary>
/// Wanted to make a simple all composassing class
/// for each item, but me tired
/// </summary>
public partial class Item : Node
{
    [Export]
    public Drink.Category type { get; set; }
}
