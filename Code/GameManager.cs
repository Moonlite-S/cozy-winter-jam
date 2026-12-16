using System.Linq;
using Godot;

/// <summary>
/// Manages state throughout the game by keeping track of
/// money, chosen drinks, and ghost patience.
/// </summary>
public partial class GameManager : Control
{
    [Export]
    public float StartTime { get; set; } = 300f;

    [Export]
    public int Money { get; set; } = 0;

    public Drink.Spirit? ChosenSpirit { get; set; }

    public int GhostCurrentPatience { get; set; } = 0;

    private Timer timer { get; set; }
    private Label timerUI { get; set; }
    private Spirit[] spirits = [];

    // Normalized to 0 to 1
    private float TimeRemaining => (float)(timer.TimeLeft / timer.WaitTime);

    public override void _Ready()
    {
        timer = GetNode<Timer>("Timer");
        timerUI = GetNode<Label>("Timer UI");

        spirits = GetNode("Spirits").GetChildren().OfType<Spirit>().ToArray();
        foreach (Spirit spr in spirits)
            spr.Clicked += OnSpiritClicked;

        timer.Timeout += OnTimeout;
        timer.OneShot = true;
        timer.Start(StartTime);
    }

    public override void _Process(double delta)
    {
        // timerUI.Text = Mathf.CeilToInt(timer.TimeLeft).ToString();
        DrawProgress(timerUI);
    }

    // TODO: Eventually replace this with real art
    private void DrawProgress(Label timerUI)
    {
        int step = Mathf.CeilToInt(TimeRemaining * 10);
        string bar = new string('█', step).PadRight(10, '░');

        timerUI.Text = bar;
    }

    private void OnTimeout()
    {
        timer.Timeout -= OnTimeout;
        GD.Print("Time's up!");
    }

    private void OnSpiritClicked(Drink.Spirit spr)
    {
        ChosenSpirit = ChosenSpirit == spr ? null : spr;

        foreach (Spirit spirit in spirits)
            spirit.SetChosen(spirit.type == ChosenSpirit);
    }
}
