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
    public BaseButton MixButton { get; set; }

    [Export]
    public int Money { get; set; } = 0;

    public Drink.Spirit? ChosenSpirit { get; set; }
    public Drink.Mixer? ChosenMixer { get; set; }
    public Drink.Extra? ChosenExtra { get; set; }

    public int GhostCurrentPatience { get; set; } = 0;

    private Timer timer { get; set; }
    private Label timerUI { get; set; }
    private SpiritNode[] spirits = [];
    private MixerNode[] mixers = [];
    private ExtraNode[] extras = [];

    private bool AllChosen => ChosenSpirit != null && ChosenMixer != null && ChosenExtra != null;

    // Percent Descent babyyyyyyy~~
    private float TimeRemaining => (float)(timer.TimeLeft / timer.WaitTime);

    public override void _Ready()
    {
        timer = GetNode<Timer>("Timer");
        timerUI = GetNode<Label>("Timer UI");

        // Fucking Yandere Dev looking ass code

        spirits = GetNode("Spirits").GetChildren().OfType<SpiritNode>().ToArray();
        foreach (SpiritNode spr in spirits)
            spr.Clicked += OnSpiritClicked;

        mixers = GetNode("Mixers").GetChildren().OfType<MixerNode>().ToArray();
        foreach (MixerNode mix in mixers)
            mix.Clicked += OnMixerClicked;

        extras = GetNode("Extras").GetChildren().OfType<ExtraNode>().ToArray();
        foreach (ExtraNode ext in extras)
            ext.Clicked += OnExtraClicked;

        MixButton.Pressed += OnMixButtonClicked;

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

        foreach (SpiritNode spirit in spirits)
            spirit.SetChosen(spirit.type == ChosenSpirit);

        OnSelectionChanged();
    }

    private void OnMixerClicked(Drink.Mixer mix)
    {
        ChosenMixer = ChosenMixer == mix ? null : mix;

        foreach (MixerNode mixer in mixers)
            mixer.SetChosen(mixer.type == ChosenMixer);

        OnSelectionChanged();
    }

    private void OnExtraClicked(Drink.Extra mix)
    {
        ChosenExtra = ChosenExtra == mix ? null : mix;

        foreach (ExtraNode extra in extras)
            extra.SetChosen(extra.type == ChosenExtra);

        OnSelectionChanged();
    }

    private void OnSelectionChanged()
    {
        MixButton.Disabled = !AllChosen;

        if (AllChosen)
            GD.Print("ALL TRIGGERED");
    }

    private void OnMixButtonClicked()
    {
        GD.Print("MIX DRINKED");
    }
}
