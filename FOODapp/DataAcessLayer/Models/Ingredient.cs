using System.ComponentModel.DataAnnotations;

namespace DataAcessLayer.Models;

public class Ingredient
{
    public int Id { get; set; }
    
    [Required]
    public string Name { get; set; }
    
    [Required]
    public bool Fluid { get; set; }
    
    [Required]
    public int StockAmount { get; set; }
    
    
}