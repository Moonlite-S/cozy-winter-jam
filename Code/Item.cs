using Godot;

/// <summary>
/// WE COOKING THIS ALL NIGHT
/// </summary>
public partial class Item : Control
{
    [Export]
    public DrinkItemData Data { get; set; }

    [Export]
    public TextureButton Button { get; set; }

    [Signal]
    public delegate void ClickedEventHandler(Item item);

    [Export]
    public Color ChosenColor { get; set; } = new Color("8a3273");

    private Tween scaleTween;

    // called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        _CreateMask(Button);

        // Button.MouseEntered += () => GD.Print($"Entered {Name}");
        // Button.MouseExited += () => GD.Print($"Exited {Name}");
        Button.Pressed += () =>
        {
            GD.Print($"Pressed {Name}");
            EmitSignal(SignalName.Clicked, this);
        };

        Button.MouseEntered += () => ScaleTo(1.1f);
        Button.MouseExited += () => ScaleTo(1f);
        Button.ButtonDown += () => ScaleTo(0.95f);
        Button.ButtonUp += () => ScaleTo(Button.IsHovered() ? 1.1f : 1f);
    }

    public void SetChosen(bool chosen)
    {
        Button.SelfModulate = chosen ? ChosenColor : Colors.White;
    }

    public override string ToString()
    {
        return Data.DisplayName;
    }

    // Automatically masks the image so that empty space aren't counted
    // towards hovers and clicks
    private static void _CreateMask(TextureButton btn)
    {
        Image image = btn.TextureNormal.GetImage();

        if (image.IsCompressed())
            image.Decompress();

        var mask = new Bitmap();
        mask.CreateFromImageAlpha(image, 0.1f);
        btn.TextureClickMask = mask;
    }

    private void ScaleTo(float amount)
    {
        Button.PivotOffset = Button.Size / 2;
        scaleTween?.Kill();
        scaleTween = CreateTween();
        scaleTween.TweenProperty(Button, "scale", Vector2.One * amount, 0.1f);
    }
}
