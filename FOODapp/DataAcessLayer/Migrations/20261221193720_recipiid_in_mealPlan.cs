using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAcessLayer.Migrations
{
    /// <inheritdoc />
    public partial class recipiid_in_mealPlan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MealPlans_Recipes_recipeId",
                table: "MealPlans");

            migrationBuilder.RenameColumn(
                name: "recipeId",
                table: "MealPlans",
                newName: "RecipeId");

            migrationBuilder.RenameIndex(
                name: "IX_MealPlans_recipeId",
                table: "MealPlans",
                newName: "IX_MealPlans_RecipeId");

            migrationBuilder.AddForeignKey(
                name: "FK_MealPlans_Recipes_RecipeId",
                table: "MealPlans",
                column: "RecipeId",
                principalTable: "Recipes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MealPlans_Recipes_RecipeId",
                table: "MealPlans");

            migrationBuilder.RenameColumn(
                name: "RecipeId",
                table: "MealPlans",
                newName: "recipeId");

            migrationBuilder.RenameIndex(
                name: "IX_MealPlans_RecipeId",
                table: "MealPlans",
                newName: "IX_MealPlans_recipeId");

            migrationBuilder.AddForeignKey(
                name: "FK_MealPlans_Recipes_recipeId",
                table: "MealPlans",
                column: "recipeId",
                principalTable: "Recipes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
