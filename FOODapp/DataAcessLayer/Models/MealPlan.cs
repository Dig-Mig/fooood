using System.ComponentModel.DataAnnotations;

namespace DataAcessLayer.Models;

public class MealPlan
{
    public int Id { get; set; }

    [Required] 
    public DateOnly Date { get; set; }
    
    [Required] 
    public int RecipeId { get; set; }
    
    public virtual Recipe Recipe { get; set; }

}