namespace FOODappApplication.Ingredients;

public class IngredientDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = String.Empty;
    
    public bool Flued { get; set; }
    
    public int StockAmount { get; set; }
    
}