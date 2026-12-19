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
    public Node2D MainNode { get; set; }

    [Export]
    public Control MixButtonUI { get; set; }

    [Export]
    public RecipeData[] recipes { get; set; }

    [Export]
    public TextureRect UIBG { get; set; }

    [Export]
    public Customer Customer { get; set; }

    // [Export]
    // public UITexture { get; set; }

    [Export]
    public int Money { get; set; } = 0;

    public List<Item> ChosenItems = new List<Item>();

    private Timer timer { get; set; }
    private Label timerUI { get; set; }

    private Label moneyUI { get; set; }

    private Item[] items;

    private string[] Categories = ["Spirits", "Mixers", "Extras"];

    private Tween scaleTween;

    public override void _Ready()
    {
        timer = GetNode<Timer>("Timer");
        timerUI = GetNode<Label>("Timer UI");
        moneyUI = GetNode<Label>("Money UI");
        moneyUI.Text = $"{Money.ToString()}G";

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

        _CreateMask((TextureButton)MixButton);
        MixButton.MouseEntered += () => ScaleTo(1.1f);
        MixButton.MouseExited += () => ScaleTo(1f);
        MixButton.ButtonDown += () => ScaleTo(0.95f);
        MixButton.ButtonUp += () => ScaleTo(MixButton.IsHovered() ? 1.1f : 1f);
    }

    public override void _Process(double delta)
    {
        timerUI.Text = $"Time Remaining: {Mathf.CeilToInt(timer.TimeLeft).ToString()} seconds.";
    }

    private void OnTimeout()
    {
        timer.Timeout -= OnTimeout;
        GD.Print("Time's up!");
        GameOverScreen();
    }

    private static void _CreateMask(TextureButton btn)
    {
        Image image = btn.TextureNormal.GetImage();

        if (image.IsCompressed())
            image.Decompress();

        var mask = new Bitmap();
        mask.CreateFromImageAlpha(image, 0.1f);
        btn.TextureClickMask = mask;
    }

    private void ScaleTo(float amount)
    {
        MixButton.PivotOffset = MixButton.Size / 2;
        scaleTween?.Kill();
        scaleTween = CreateTween();
        scaleTween.TweenProperty(MixButton, "scale", Vector2.One * amount, 0.1f);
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

    /// I DON'T HAVE TIME TO MAKE ANOTHER SCENE AHHHHHH
    private void GameOverScreen()
    {
        var BG = new ColorRect();
        BG.Color = Colors.Black;
        BG.Size = new Vector2(2000f, 1000f);
        BG.ZIndex = 50;

        var MoneyEarned = new Label();
        MoneyEarned.Text =
            $"You earned: {Money} Gold!\nNot enough to pay your debts unfortunately! Play again?";
        MoneyEarned.Position = new Vector2(350f, 200f);
        MoneyEarned.HorizontalAlignment = HorizontalAlignment.Center;
        MoneyEarned.ZIndex = 51;

        var ResetButton = new Button();
        ResetButton.Text = "Play Again";
        ResetButton.Size = new Vector2(200f, 100f);
        ResetButton.Position = new Vector2(450f, 300f);
        ResetButton.ZIndex = 51;
        ResetButton.Pressed += () => GetTree().ReloadCurrentScene();

        MainNode.AddChild(BG);
        MainNode.AddChild(MoneyEarned);
        MainNode.AddChild(ResetButton);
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
        {
            GD.Print($"CORRECT DRINK MIXED: {recipe_name}");
            AddMoney(100);
        }
        else if (result)
        {
            GD.Print($"MIX DRINKED: {recipe_name}");
            AddMoney(5);
        }
        else
            GD.Print("NOT A VALID DRINK");

        Customer.CustomerLeave();
        Customer.CreateCustomer();
        ClearChosenSelection();
    }

    private void AddMoney(int mon)
    {
        Money += mon;
        moneyUI.Text = $"{Money.ToString()}G";
    }

    private void ClearChosenSelection()
    {
        ChosenItems.Clear();
        foreach (Item it in items)
            it.SetChosen(ChosenItems.Contains(it));

        MixButtonUI.Visible = false;
    }

    private void OnCustomerTimeout(Customer cust)
    {
        GD.Print("Ghost mad, leaving...");
        cust.CreateCustomer();
    }
}
