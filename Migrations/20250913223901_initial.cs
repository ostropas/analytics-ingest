using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AnalyticsServer.Migrations
{
    /// <inheritdoc />
    public partial class initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "analytics_events",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "UUID", nullable: false),
                    AppVersion = table.Column<string>(type: "String", nullable: false),
                    UserId = table.Column<Guid>(type: "UUID", nullable: false),
                    UserTimestamp = table.Column<DateTime>(type: "DateTime", nullable: false),
                    ServerUTCTimestamp = table.Column<DateTime>(type: "DateTime", nullable: false),
                    EventName = table.Column<string>(type: "String", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_analytics_events", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "analytics_bool_parameters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "UUID", nullable: false),
                    AnalyticsEventId = table.Column<Guid>(type: "UUID", nullable: false),
                    Name = table.Column<string>(type: "String", nullable: false),
                    Value = table.Column<bool>(type: "Bool", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_analytics_bool_parameters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_analytics_bool_parameters_analytics_events_AnalyticsEventId",
                        column: x => x.AnalyticsEventId,
                        principalTable: "analytics_events",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "analytics_datetime_parameters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "UUID", nullable: false),
                    AnalyticsEventId = table.Column<Guid>(type: "UUID", nullable: false),
                    Name = table.Column<string>(type: "String", nullable: false),
                    Value = table.Column<DateTime>(type: "DateTime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_analytics_datetime_parameters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_analytics_datetime_parameters_analytics_events_AnalyticsEventId",
                        column: x => x.AnalyticsEventId,
                        principalTable: "analytics_events",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "analytics_double_parameters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "UUID", nullable: false),
                    AnalyticsEventId = table.Column<Guid>(type: "UUID", nullable: false),
                    Name = table.Column<string>(type: "String", nullable: false),
                    Value = table.Column<double>(type: "Float64", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_analytics_double_parameters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_analytics_double_parameters_analytics_events_AnalyticsEventId",
                        column: x => x.AnalyticsEventId,
                        principalTable: "analytics_events",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "analytics_guid_parameters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "UUID", nullable: false),
                    AnalyticsEventId = table.Column<Guid>(type: "UUID", nullable: false),
                    Name = table.Column<string>(type: "String", nullable: false),
                    Value = table.Column<Guid>(type: "UUID", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_analytics_guid_parameters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_analytics_guid_parameters_analytics_events_AnalyticsEventId",
                        column: x => x.AnalyticsEventId,
                        principalTable: "analytics_events",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "analytics_int_parameters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "UUID", nullable: false),
                    AnalyticsEventId = table.Column<Guid>(type: "UUID", nullable: false),
                    Name = table.Column<string>(type: "String", nullable: false),
                    Value = table.Column<int>(type: "Int32", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_analytics_int_parameters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_analytics_int_parameters_analytics_events_AnalyticsEventId",
                        column: x => x.AnalyticsEventId,
                        principalTable: "analytics_events",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "analytics_string_parameters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "UUID", nullable: false),
                    AnalyticsEventId = table.Column<Guid>(type: "UUID", nullable: false),
                    Name = table.Column<string>(type: "String", nullable: false),
                    Value = table.Column<string>(type: "String", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_analytics_string_parameters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_analytics_string_parameters_analytics_events_AnalyticsEventId",
                        column: x => x.AnalyticsEventId,
                        principalTable: "analytics_events",
                        principalColumn: "Id");
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "analytics_bool_parameters");

            migrationBuilder.DropTable(
                name: "analytics_datetime_parameters");

            migrationBuilder.DropTable(
                name: "analytics_double_parameters");

            migrationBuilder.DropTable(
                name: "analytics_guid_parameters");

            migrationBuilder.DropTable(
                name: "analytics_int_parameters");

            migrationBuilder.DropTable(
                name: "analytics_string_parameters");

            migrationBuilder.DropTable(
                name: "analytics_events");
        }
    }
}
