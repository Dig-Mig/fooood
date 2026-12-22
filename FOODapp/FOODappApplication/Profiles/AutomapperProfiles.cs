using AutoMapper;
using DataAcessLayer.Models;
using FOODappApplication.Recipes;
using FOODappApplication.Ingredients;
using FOODappApplication.Mealplans;

namespace FOODappApplication.Profiles;

public class AutomapperProfiles : Profile
{
    public AutomapperProfiles()
    {
        CreateMap<Recipe, RecipeDTO>();
        CreateMap<RecipeIngredient, RecipeIngredientDTO>();
        CreateMap<Ingredient, IngredientDTO>();
        CreateMap<RecipeDTO, Recipe>();
        CreateMap<RecipeIngredientDTO, RecipeIngredient>();
        CreateMap<IngredientDTO, Ingredient>();
        CreateMap<MealPlan, MealPlanDto>();
        CreateMap<MealPlanDto, MealPlan>().ForMember(d=>d.RecipeId,
            m=>m.MapFrom(d=>d.Recipe.Id));


    }
}