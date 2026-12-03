using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Recipe")]
public class RecipeData : ScriptableObject
{
    public List<RecipeItem> recipe;
    public ItemData result;
}