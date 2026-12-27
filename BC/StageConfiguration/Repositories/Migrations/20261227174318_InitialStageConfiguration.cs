using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AIExperts.BC.StageConfiguration.Repositories.Migrations
{
    /// <inheritdoc />
    public partial class InitialStageConfiguration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // CREATE SCHEMA needs its own batch, including inside an idempotent script.
            migrationBuilder.Sql("EXEC(N'CREATE SCHEMA [StageConfiguration]');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP SCHEMA [StageConfiguration];");

        }
    }
}
