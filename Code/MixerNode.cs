using Godot;

public partial class MixerNode : CenterContainer
{
    [Export]
    public Drink.Mixer type { get; private set; }

    [Export]
    public TextureButton Button { get; private set; }

    [Signal]
    public delegate void ClickedEventHandler(Drink.Mixer mix);

    [Export]
    public Color ChosenColor { get; set; } = new Color("8a3273");

    // called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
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
        Button.SelfModulate = chosen ? ChosenColor : Colors.White;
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
