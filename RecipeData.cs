using Godot;

/// <summary>
/// Interface that decides how recipes
/// are made.
///
/// It MUST consist of at least one Spirit and Mixer.
/// And Extra is optional.
[GlobalClass]
public partial class RecipeData : Resource
{
    [Export]
    public string DisplayName { get; set; }

    [Export]
    public DrinkItemData slot1 { get; set; }

    [Export]
    public DrinkItemData slot2 { get; set; }

    [Export]
    public DrinkItemData? slot3Optional { get; set; }
}
