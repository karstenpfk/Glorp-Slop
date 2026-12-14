using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ingredientData", menuName = "recipeData")]
public class RecipeData : ScriptableObject
{
    public List<string> ingredientenLijst;
    public ItemData resultaat;
}
