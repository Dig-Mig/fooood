using FOODappApplication.Ingredients;
using FOODappApplication.Mealplans;
using FOODappApplication.Recipes;
using Newtonsoft.Json;

namespace Frontend.Reposetory;

public class FoodRepo
{
    private HttpClient _client;
    //TODO: url skal flyttes ind i conf fil
    private readonly string _apiUrl = "http://localhost:5295";

    public FoodRepo(HttpClient httpClient)
    {
        _client = httpClient;
        _client.BaseAddress = new Uri(_apiUrl);
        
    }

    public async Task<List<RecipeDTO>> GetRecipes()
    {
        var response = await _client.GetAsync($"/api/Recipes");
        if (response.IsSuccessStatusCode)
            return await response.Content.ReadFromJsonAsync<List<RecipeDTO>>();
        else
        {
            return new List<RecipeDTO>();
        }
    }

    
    public async Task<bool> OpretRecipes(RecipeDTO recipe)
    {
        
        var response = await _client.PostAsync("api/recipes",JsonContent.Create(recipe));
        if (response.IsSuccessStatusCode)
            return true;
        else
        {
            return false;
        }
    }
    
    
    public async Task<RecipeDTO?> getRecipe(int Id)
    {
        
        var response = await _client.GetAsync($"api/Recipes/{Id}");
        if (response.IsSuccessStatusCode)
            return await response.Content.ReadFromJsonAsync<RecipeDTO>();
        else
        {
            return null;
        }
    }
    
    

    public async Task<bool> sletRecipe(int id)
    {
        var responce = await _client.DeleteAsync($"api/Recipes/{id}");
        if (responce.IsSuccessStatusCode)
            return true;
        else
        {
            return false;
        }
    }
    
    public async Task<IngredientDTO?> GetIngredient(int id)
    {
        var responce = await _client.GetAsync($"api/Ingredients/{id}");
        if (responce.IsSuccessStatusCode)
            return await responce.Content.ReadFromJsonAsync<IngredientDTO>();
        else
        {
            return null;
        }
    }
    
    public async Task<List<IngredientDTO>> getIngredients()
    {
        var response = await _client.GetAsync($"api/Ingredients");
        if (response.IsSuccessStatusCode)
            return await response.Content.ReadFromJsonAsync<List<IngredientDTO>>();
        else
        {
            return new List<IngredientDTO>();
        }
    }
    public async Task<bool> PostIngredient(IngredientDTO ingredient)
    {
        var responce = await _client.PostAsync($"api/Ingredients/", JsonContent.Create(ingredient));
        if (responce.IsSuccessStatusCode)
            return true;
        else
        {
            return false;
        }
    }
    
    public async Task<bool> DeleteIngredient(int id)
    {
        var response = await _client.DeleteAsync($"api/Ingredients/{id}");
        if (response.IsSuccessStatusCode)
            return true;
        else
        {
            return false;
        }
    }

    public async Task<List<MealPlanDto>> GetMealPlans()
    {
        List<MealPlanDto> output = new List<MealPlanDto>();
        
        var responce = await _client.GetAsync("api/MealPlan");
        if (responce.IsSuccessStatusCode)
        {
            output = await responce.Content.ReadFromJsonAsync<List<MealPlanDto>>();
        }
        
        return output;
    }
    public async Task<bool> OpretMealplan(MealPlanDto mealPlan)
    {
        
        var responce = await _client.PostAsync("api/MealPlan", JsonContent.Create(mealPlan));
        if (responce.IsSuccessStatusCode)
        {
            return true;
        }
        return false;
    }
}