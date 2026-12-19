using Godot;

public partial class ItemButton : TextureButton
{
    [Signal]
    public delegate void ClickedEventHandler(Drink.Spirit spr);

    private Image _Image;

    // called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        _Image = this.TextureNormal.GetImage();

        _CreateMask(_Image);

        // Button.MouseEntered += () => GD.Print($"Entered {Name}");
        // Button.MouseExited += () => GD.Print($"Exited {Name}");
        this.Pressed += () =>
        {
            GD.Print($"Pressed {Name}");
            // EmitSignal(SignalName.Clicked, Variant.From(type));
        };
    }

    private void SetChosen(bool chosen)
    {
        this.SelfModulate = chosen ? new Color("8a3273") : Colors.White;
    }

    // Automatically masks the image so that empty space aren't counted
    // towards hovers and clicks
    private void _CreateMask(Image image)
    {
        if (image.IsCompressed())
            image.Decompress();

        var mask = new Bitmap();
        mask.CreateFromImageAlpha(image, 0.1f);
        this.TextureClickMask = mask;
    }
}
