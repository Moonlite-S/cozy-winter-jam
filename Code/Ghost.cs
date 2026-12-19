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

    [Export]
    public CenterContainer WantUI { get; set; }

    [Export]
    public RecipeData[] recipes { get; set; }

    // public CustomerGhost.CustomerType type { get; set; } // Unused
    public RecipeData ChosenRecipe { get; set; }

    private Label label { get; set; }
    private CenterContainer recipeUI { get; set; }

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        label = GetNode<Control>("CustomerOrder").GetNode<Label>("Label");
        recipeUI = GetNode<Control>("CustomerOrder").GetNode<CenterContainer>("CenterContainer");

        var random = new RandomNumberGenerator();
        ChosenRecipe = PickDrink(random);
        sprite.SelfModulate = _RandomColorGeneration(random);
    }

    private RecipeData PickDrink(RandomNumberGenerator random)
    {
        RecipeData chosen = recipes[random.RandiRange(0, recipes.Length - 1)];
        label.Text = $"Wants:\n{chosen.DisplayName}";
        GD.Print($"Chosen drink: {chosen.DisplayName}");
        return chosen;
    }

    private Color _RandomColorGeneration(RandomNumberGenerator random)
    {
        float hue = random.RandfRange(0, 1);
        float saturation = random.RandfRange(0.2f, 0.5f);
        float value = random.RandfRange(.85f, 1);
        // int alpha = random.RandiRange(85, 100); Maybe??? Idk

        GD.Print($"Hue: {hue}, Sat: {saturation}, Value: {value}");

        return Color.FromHsv(hue, saturation, value, 1);
    }
}
