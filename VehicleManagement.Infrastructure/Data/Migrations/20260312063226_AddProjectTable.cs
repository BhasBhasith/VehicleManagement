using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VehicleManagement.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddProjectTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Projects",
                columns: table => new
                {
                    ProjectId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ClientContactPerson = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ClientPhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ClientEmail = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ProjectName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    SiteAddress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    GpsLocation = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    AgreementDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ProjectEstimationFrom = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ProjectEstimationTo = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ProjectEstimatedBudget = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ProjectDescription = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    ProjectManagerName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ProjectManagerContact = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ProjectTeamMembers = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    BillingCycle = table.Column<int>(type: "int", nullable: false),
                    ProjectStatus = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projects", x => x.ProjectId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Projects");
        }
    }
}
