using System.Collections.Generic;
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
    public Control MixButtonUI { get; set; }

    [Export]
    public int Money { get; set; } = 0;

    public List<Item> ChosenItems = new List<Item>();

    public int GhostCurrentPatience { get; set; } = 0;

    private Timer timer { get; set; }
    private Label timerUI { get; set; }

    private Item[] items;

    private string[] Categories = ["Spirits", "Mixers", "Extras"];

    // Percent Descent babyyyyyyy~~
    private float TimeRemaining => (float)(timer.TimeLeft / timer.WaitTime);

    public override void _Ready()
    {
        timer = GetNode<Timer>("Timer");
        timerUI = GetNode<Label>("Timer UI");

        List<Item> temp_items = new List<Item>();
        foreach (string cate in Categories)
            temp_items.AddRange(GetNode(cate).GetChildren().OfType<Item>().ToArray());
        items = temp_items.ToArray();

        foreach (Item it in items)
            it.Clicked += OnClicked;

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

    private void OnClicked(Item item)
    {
        if (!ChosenItems.Contains(item))
            ChosenItems.Add(item);
        else
            ChosenItems.Remove(item);

        foreach (Item it in items)
            it.SetChosen(ChosenItems.Contains(it));

        OnSelectionChanged();
    }

    private void OnSelectionChanged()
    {
        bool SpiritChosen = false,
            MixerChosen = false,
            ExtraChosen = false;

        foreach (Item it in ChosenItems)
        {
            if (it.Data.Category == Drink.Category.Spirit)
                SpiritChosen = true;
            else if (it.Data.Category == Drink.Category.Mixer)
                MixerChosen = true;
            else if (it.Data.Category == Drink.Category.Extra)
                ExtraChosen = true;
        }

        MixButtonUI.Visible = (SpiritChosen && MixerChosen && ExtraChosen);
    }

    private void OnMixButtonClicked()
    {
        GD.Print("MIX DRINKED");
    }
}
