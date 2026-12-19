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
    public RecipeData[] recipes { get; set; }

    [Export]
    public Customer Customer { get; set; }

    [Export]
    public int Money { get; set; } = 0;

    public List<Item> ChosenItems = new List<Item>();

    private Timer timer { get; set; }
    private Label timerUI { get; set; }

    private Item[] items;

    private string[] Categories = ["Spirits", "Mixers", "Extras"];

    // private float TimeRemaining => (float)(timer.TimeLeft / timer.WaitTime);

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
        Customer.OutOfTime += OnCustomerTimeout;

        timer.Timeout += OnTimeout;
        timer.OneShot = true;
        timer.Start(StartTime);
    }

    public override void _Process(double delta)
    {
        timerUI.Text = $"Time Remaining: {Mathf.CeilToInt(timer.TimeLeft).ToString()} seconds.";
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
            MixerChosen = false;

        foreach (Item it in ChosenItems)
        {
            if (it.Data.Category == Drink.Category.Spirit)
                SpiritChosen = true;
            else if (it.Data.Category == Drink.Category.Mixer)
                MixerChosen = true;
        }

        MixButtonUI.Visible = (SpiritChosen && MixerChosen);
    }

    /// <summary>
    /// Simply checks any recipe matches with any
    /// of the selected items.
    /// It still needs to pass through another check
    /// to verify if the drink is what the customer wants.
    /// </summary>
    /// <remarks>
    /// WARNING: If *result* is false at the end due to *VerifyRecipe*,
    /// then *DisplayName* will be null since that property
    /// can only be filled when it reaches a valid recipe.
    /// I could fix it by setting it to be an empty string,
    /// but its fixed using the guard clause on *MixButtonDrink()*.
    /// </remarks>
    private (string recipe_name, bool result) CheckRecipe()
    {
        (string recipe_name, bool result) SelectedRecipe = default;
        bool check = recipes.Any(rec =>
        {
            (string recipe_name, bool result) check = rec.VerifyRecipe(ChosenItems);
            if (check.result)
                SelectedRecipe = check;

            return check.result;
        });

        return SelectedRecipe;
    }

    private void OnMixButtonClicked()
    {
        GD.Print($"Current item list {string.Join(",", ChosenItems)}");

        (string recipe_name, bool result) = CheckRecipe();

        if (result && recipe_name.Equals(Customer.CurrentCustomer.ChosenRecipe.DisplayName))
            GD.Print($"CORRECT DRINK MIXED: {recipe_name}");
        else if (result)
            GD.Print($"MIX DRINKED: {recipe_name}");
        else
            GD.Print("NOT A VALID DRINK");
    }

    private void OnCustomerTimeout(Customer cust)
    {
        GD.Print("Ghost mad, leaving...");
        cust.CreateCustomer();
    }
}
