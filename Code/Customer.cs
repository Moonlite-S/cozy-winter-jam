using Godot;

/// <summary>
/// Handles the Current Customer at the counter.
/// </summary>
/// <remarks>
/// <para>
/// Manages Customer Patience and when to leave and spawn
/// new Ghosts.
/// </para>
/// <para>
/// Also manages potential money given.
/// There's a set range by default, then
/// depending on how fast (or slow) the player delivers the drink,
/// the money rewarded is increased by a small factor
/// (or decreased if too long by a small factor, or none at all if failed to make the drink in time).
/// </para>
/// </remarks>
public partial class Customer : Node
{
    [Export]
    public int DefaultPatience { get; set; } = 100;

    public int GhostCurrentPatience { get; set; }

    [Signal]
    public delegate void OutOfTimeEventHandler();

    [Signal]
    public delegate void DrinkDeliveredEventHandler();

    [Export]
    public Label meter { get; set; }

    private Timer timer { get; set; }
    private int maxMoneyOffered { get; set; }

    private float TimeRemaining => (float)(timer.TimeLeft / timer.WaitTime);

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        var random = new RandomNumberGenerator();

        GhostCurrentPatience = DefaultPatience;
        timer = GetNode<Timer>("TimerCustomer");
        maxMoneyOffered = random.RandiRange(150, 200);

        timer.OneShot = true;
        timer.Timeout += OnTimeout;
        timer.Start(DefaultPatience);
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
        DrawProgress(meter);
    }

    private void OnTimeout()
    {
        timer.Timeout -= OnTimeout;

        EmitSignal(SignalName.OutOfTime);
    }

    private void OnDrinkDelivered()
    {
        EmitSignal(SignalName.DrinkDelivered);
    }

    private void DrawProgress(Label timerUI)
    {
        int step = Mathf.CeilToInt(TimeRemaining * 10);
        string bar = new string('█', step).PadRight(10, '░');

        timerUI.Text = bar;
    }
}
