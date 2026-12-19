using System.Collections.Generic;
using System.Linq;
using Godot;

/// <summary>
/// Interface that decides how recipes
/// are made.
///
/// It MUST consist of at least one Spirit and Mixer.
/// And Extra is optional.
/// A recipe can only contain at most 1 of an item (so no dupes)
[GlobalClass]
public partial class RecipeData : Resource
{
    [Export]
    public string DisplayName { get; set; }

    [Export]
    public DrinkItemData slot1 { get; set; }

    [Export]
    public DrinkItemData slot2 { get; set; }

    [Export]
    public DrinkItemData? slot3Optional { get; set; }

    /// <summary>
    /// Compares params to the recipe to ensure they match.
    /// Recipes with an optional extra MUST be the right one.
    /// Otherwise, recipes with no extra can have one and still be correct.
    ///
    /// While the signature has a specific layout, each of them
    /// are checked against all slots (since the slots themselves can be of any category)
    ///
    public (string recipe_name, bool result) VerifyRecipe(List<Item> items)
    {
        bool firstCond = items.Any(i => slot1 == i.Data);
        bool secondCond = items.Any(i => slot2 == i.Data);
        bool thirdCond = slot3Optional == null || items.Any(i => slot3Optional == i.Data);

        bool checkIfAllIngredientsExist = firstCond && secondCond && thirdCond;

        bool checkIfOnlySelectedExist = items.All(i =>
            slot1 == i.Data
            || slot2 == i.Data
            || (slot3Optional is not null && slot3Optional == i.Data)
        );

        return (DisplayName, checkIfAllIngredientsExist && checkIfOnlySelectedExist);
    }
}
