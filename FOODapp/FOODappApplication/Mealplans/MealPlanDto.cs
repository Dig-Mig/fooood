using FOODappApplication.Recipes;

namespace FOODappApplication.Mealplans;

public class MealPlanDto
{
    public int Id { get; set; }
    
    public int RecipeId { get; set; }
    
    public DateOnly Date { get; set; }
    
    public virtual RecipeDTO Recipe { get; set; }

}