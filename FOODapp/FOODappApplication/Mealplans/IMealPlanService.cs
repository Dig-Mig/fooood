using DataAcessLayer.Models;

namespace FOODappApplication.Mealplans;

public interface IMealPlanService
{
    Task<List<MealPlanDto>> getAllMealPlans();
    Task<int> MakeMealPlan(MealPlanDto madplan);
}