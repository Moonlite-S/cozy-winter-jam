using Godot;

public partial class Spirit : Control
{
    [Export]
    public Drink.Spirit type { get; private set; }

    [Signal]
    public delegate void ClickedEventHandler(Drink.Spirit spr);

    private TextureButton Button { get; set; }

    // called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        Button = GetNode<TextureButton>("TextureButton");
        _CreateMask(Button);

        // Button.MouseEntered += () => GD.Print($"Entered {Name}");
        // Button.MouseExited += () => GD.Print($"Exited {Name}");
        Button.Pressed += () =>
        {
            GD.Print($"Pressed {Name}");
            EmitSignal(SignalName.Clicked, Variant.From(type));
        };
    }

    public void SetChosen(bool chosen)
    {
        Button.SelfModulate = chosen ? new Color("8a3273") : Colors.White;
    }

    // Automatically masks the image so that empty space aren't counted
    // towards hovers and clicks
    private void _CreateMask(TextureButton btn)
    {
        Image image = btn.TextureNormal.GetImage();

        if (image.IsCompressed())
            image.Decompress();

        var mask = new Bitmap();
        mask.CreateFromImageAlpha(image, 0.1f);
        btn.TextureClickMask = mask;
    }
}
