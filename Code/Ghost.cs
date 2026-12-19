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
    public float SlideDistance { get; set; } = 500f;

    [Export]
    public Control WantUI { get; set; }

    [Export]
    public HBoxContainer recipeUI { get; set; }

    [Export]
    public RecipeData[] recipes { get; set; }

    [Export]
    public Label label { get; set; }

    // public CustomerGhost.CustomerType type { get; set; } // Unused
    public RecipeData ChosenRecipe { get; set; }

    private Tween moveTweenAnimation;

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        WantUI.Visible = false;

        var random = new RandomNumberGenerator();
        ChosenRecipe = PickDrink(random);
        ShowRecipeUI();
        sprite.SelfModulate = _RandomColorGeneration(random);
    }

    public void Enter()
    {
        Vector2 target = Position;
        Position += Vector2.Right * SlideDistance;
        SlideTo(target, Tween.EaseType.Out);
        moveTweenAnimation.Finished += () => WantUI.Visible = true;
    }

    public void Leave()
    {
        SlideTo(Position + Vector2.Right * SlideDistance, Tween.EaseType.In);
        WantUI.Visible = false;
        moveTweenAnimation.Finished += () => QueueFree();
    }

    private void SlideTo(Vector2 target, Tween.EaseType ease)
    {
        moveTweenAnimation?.Kill();
        moveTweenAnimation = CreateTween();
        moveTweenAnimation
            .TweenProperty(this, "position", target, 0.6f)
            .SetTrans(Tween.TransitionType.Cubic)
            .SetEase(ease);
    }

    private RecipeData PickDrink(RandomNumberGenerator random)
    {
        RecipeData chosen = recipes[random.RandiRange(0, recipes.Length - 1)];
        label.Text = $"Wants:\n{chosen.DisplayName}";
        GD.Print($"Chosen drink: {chosen.DisplayName}");
        return chosen;
    }

    private void ShowRecipeUI()
    {
        /// 1. Get recipe from PickDrink
        if (ChosenRecipe == null)
            return;

        /// 2. Get their pictures and show them
        foreach (Texture2D tex in ChosenRecipe.sprites)
        {
            TextureRect node = new TextureRect();
            node.Texture = tex;
            node.CustomMinimumSize = new Vector2(50, 50);
            node.TextureFilter = CanvasItem.TextureFilterEnum.Nearest;
            node.StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered;
            node.ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize;

            recipeUI.AddChild(node);
        }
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
