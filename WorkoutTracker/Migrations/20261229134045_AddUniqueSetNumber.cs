using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WorkoutTracker.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueSetNumber : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_WorkoutSets_WorkoutExerciseId_SetNumber",
                table: "WorkoutSets",
                columns: new[] { "WorkoutExerciseId", "SetNumber" },
                unique: true);
            migrationBuilder.DropIndex(
                name: "IX_WorkoutSets_WorkoutExerciseId",
                table: "WorkoutSets");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_WorkoutSets_WorkoutExerciseId",
                table: "WorkoutSets",
                column: "WorkoutExerciseId");
            migrationBuilder.DropIndex(
                name: "IX_WorkoutSets_WorkoutExerciseId_SetNumber",
                table: "WorkoutSets");

        }
    }
}
