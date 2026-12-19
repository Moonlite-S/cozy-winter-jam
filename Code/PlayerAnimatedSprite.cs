using Godot;

public partial class PlayerAnimatedSprite : AnimatedSprite2D
{
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        Autoplay = "Idle";
    }
}
