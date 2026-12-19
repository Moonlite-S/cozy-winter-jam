using Godot;

/// <summary>
/// Handles all the different types of Ghosts
/// that the player can encounter.
/// From different colors to patterns to
/// even a rare shiny variant!
/// </summary>
public partial class Ghost : Node2D
{
    [Export]
    public Sprite2D sprite { get; set; }

    public CustomerGhost.CustomerType type { get; set; }

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        sprite.SelfModulate = _RandomColorGeneration();
    }

    private Color _RandomColorGeneration()
    {
        var random = new RandomNumberGenerator();

        float hue = random.RandfRange(0, 1);
        float saturation = random.RandfRange(0.2f, 0.5f);
        float value = random.RandfRange(.85f, 1);
        // int alpha = random.RandiRange(85, 100); Maybe??? Idk

        GD.Print($"Hue: {hue}, Sat: {saturation}, Value: {value}");

        return Color.FromHsv(hue, saturation, value, 1);
    }
}
