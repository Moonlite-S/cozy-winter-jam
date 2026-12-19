#nullable enable

using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>
/// Interface that decides how recipes
/// are made.
/// </summary>
/// <remarks>
/// <para>
/// It MUST consist of at least one Spirit and Mixer.
/// And Extra is optional.
/// </para>
/// <para>
/// A recipe can only contain at most 1 of an item (so no dupes)
/// </para>
/// </remarks>
[GlobalClass]
public partial class RecipeData : Resource
{
    [Export]
    public string DisplayName { get; set; } = "";

    [Export]
    public DrinkItemData slot1 { get; set; } = null!;

    [Export]
    public DrinkItemData slot2 { get; set; } = null!;

    [Export]
    public Texture2D[] sprites { get; set; } = null!; // Used in Ghost's ShowRecipeUI()

    [Export]
    public DrinkItemData? slot3 { get; set; }

    /// <summary>
    /// Compares params to the recipe to ensure they match.
    ///
    /// While the signature has a specific layout, each of them
    /// are checked against all slots (since the slots themselves can be of any category)
    ///
    ///
    public (string recipe_name, bool result) VerifyRecipe(List<Item> items)
    {
        bool firstCond = items.Any(i => slot1 == i.Data);
        bool secondCond = items.Any(i => slot2 == i.Data);
        bool thirdCond = slot3 is null || items.Any(i => slot3 == i.Data);

        bool checkIfAllIngredientsExist = firstCond && secondCond && thirdCond;

        bool checkIfOnlySelectedExist = items.All(i =>
            slot1 == i.Data || slot2 == i.Data || (slot3 is not null && slot3 == i.Data)
        );

        return (DisplayName, checkIfAllIngredientsExist && checkIfOnlySelectedExist);
    }
}
