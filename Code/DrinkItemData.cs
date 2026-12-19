using Godot;

[GlobalClass]
public partial class DrinkItemData : Resource
{
    [Export]
    public string DisplayName { get; set; }

    [Export]
    public Drink.Category Category { get; set; }
}
