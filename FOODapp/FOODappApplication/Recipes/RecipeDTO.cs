using AutoMapper;
using DataAcessLayer.Enums;
using DataAcessLayer.Models;
using FOODappApplication.Ingredients;

namespace FOODappApplication.Recipes;
public class RecipeDTO
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string? Link { get; set; }
    public string? Description { get; set; }
    public int Servings { get; set; }
    public KitchenType KitchenType { get; set; }
    
    public List<RecipeIngredientDTO> RecipeIngredients { get; set; }
}

public class RecipeIngredientDTO
{
    public int Id { get; set; }
    
    public int RecipeId { get; set; }
    public IngredientDTO ingredient { get; set; }
    public int Amount { get; set; }
}

