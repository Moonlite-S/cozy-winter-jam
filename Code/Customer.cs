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

    [Export]
    public PackedScene CustomerNode { get; set; }

    [Export]
    public int PositionX { get; set; }

    [Export]
    public int PositionY { get; set; }

    public int GhostCurrentPatience { get; set; }

    [Signal]
    public delegate void OutOfTimeEventHandler(Customer cust);

    [Signal]
    public delegate void DrinkDeliveredEventHandler();

    [Export]
    public Label meter { get; set; }

    public Ghost CurrentCustomer { get; set; }

    private Timer timer { get; set; }
    private int maxMoneyOffered { get; set; }

    private float TimeRemaining => (float)(timer.TimeLeft / timer.WaitTime);

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        GhostCurrentPatience = DefaultPatience;
        timer = GetNode<Timer>("TimerCustomer");

        if (CurrentCustomer == null)
            CreateCustomer();

        timer.OneShot = true;
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
        DrawProgress(meter);
    }

    public void CreateCustomer()
    {
        CurrentCustomer = CustomerNode.Instantiate<Ghost>();
        CurrentCustomer.Position = new Vector2(PositionX, PositionY);
        OnCustomerSpawn();

        AddChild(CurrentCustomer);
    }

    public void CustomerLeave()
    {
        GD.Print("leaving");
        timer.Timeout -= OnTimeout;
        CurrentCustomer.QueueFree();
    }

    private void OnCustomerSpawn()
    {
        var random = new RandomNumberGenerator();
        maxMoneyOffered = random.RandiRange(150, 200);
        timer.Timeout += OnTimeout;
        timer.Start(DefaultPatience);
    }

    private void OnTimeout()
    {
        CustomerLeave();

        EmitSignal(SignalName.OutOfTime, this);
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
