using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MinimalApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class userauth : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "UsersHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", null)
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "PeriodEnd")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "PeriodStart")
                .OldAnnotation("SqlServer:IsTemporal", true)
                .OldAnnotation("SqlServer:TemporalHistoryTableName", "UsersHistory")
                .OldAnnotation("SqlServer:TemporalHistoryTableSchema", null)
                .OldAnnotation("SqlServer:TemporalPeriodEndColumnName", "PeriodEnd")
                .OldAnnotation("SqlServer:TemporalPeriodStartColumnName", "PeriodStart");

            migrationBuilder.AddColumn<int>(
                name: "PermitLimit",
                table: "Users",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "UsersHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", null)
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "PeriodEnd")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "PeriodStart");

            migrationBuilder.AddColumn<int>(
                name: "RateLimitWindowInMinutes",
                table: "Users",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "UsersHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", null)
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "PeriodEnd")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "PeriodStart");

            migrationBuilder.AddColumn<string>(
                name: "Salt",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true)
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "UsersHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", null)
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "PeriodEnd")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "PeriodStart");

            migrationBuilder.UpdateData(
                table: "TodoItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2025, 11, 19, 0, 58, 33, 20, DateTimeKind.Utc).AddTicks(8231));

            migrationBuilder.InsertData(
                table: "TodoItems",
                columns: new[] { "Id", "CreatedOn", "IsCompleted", "Title", "UserId" },
                values: new object[,]
                {
                    { 2, new DateTime(2025, 11, 19, 0, 58, 33, 20, DateTimeKind.Utc).AddTicks(8282), false, "Todo Item 2", 1 },
                    { 3, new DateTime(2025, 11, 19, 0, 58, 33, 20, DateTimeKind.Utc).AddTicks(8289), false, "Todo Item 3", 1 },
                    { 4, new DateTime(2025, 11, 19, 0, 58, 33, 20, DateTimeKind.Utc).AddTicks(8297), false, "Todo Item 4", 1 },
                    { 5, new DateTime(2025, 11, 19, 0, 58, 33, 20, DateTimeKind.Utc).AddTicks(8487), false, "Todo Item 5", 1 },
                    { 6, new DateTime(2025, 11, 19, 0, 58, 33, 20, DateTimeKind.Utc).AddTicks(8506), false, "Todo Item 6", 1 },
                    { 7, new DateTime(2025, 11, 19, 0, 58, 33, 20, DateTimeKind.Utc).AddTicks(8514), false, "Todo Item 7", 1 },
                    { 8, new DateTime(2025, 11, 19, 0, 58, 33, 20, DateTimeKind.Utc).AddTicks(8521), false, "Todo Item 8", 1 },
                    { 9, new DateTime(2025, 11, 19, 0, 58, 33, 20, DateTimeKind.Utc).AddTicks(8529), false, "Todo Item 9", 1 },
                    { 10, new DateTime(2025, 11, 19, 0, 58, 33, 20, DateTimeKind.Utc).AddTicks(8537), false, "Todo Item 10", 1 },
                    { 11, new DateTime(2025, 11, 19, 0, 58, 33, 20, DateTimeKind.Utc).AddTicks(8545), false, "Todo Item 11", 1 },
                    { 12, new DateTime(2025, 11, 19, 0, 58, 33, 20, DateTimeKind.Utc).AddTicks(8552), false, "Todo Item 12", 1 },
                    { 13, new DateTime(2025, 11, 19, 0, 58, 33, 20, DateTimeKind.Utc).AddTicks(8559), false, "Todo Item 13", 1 },
                    { 14, new DateTime(2025, 11, 19, 0, 58, 33, 20, DateTimeKind.Utc).AddTicks(8566), false, "Todo Item 14", 1 },
                    { 15, new DateTime(2025, 11, 19, 0, 58, 33, 20, DateTimeKind.Utc).AddTicks(8573), false, "Todo Item 15", 1 },
                    { 16, new DateTime(2025, 11, 19, 0, 58, 33, 20, DateTimeKind.Utc).AddTicks(8579), false, "Todo Item 16", 1 },
                    { 17, new DateTime(2025, 11, 19, 0, 58, 33, 20, DateTimeKind.Utc).AddTicks(8586), false, "Todo Item 17", 1 },
                    { 18, new DateTime(2025, 11, 19, 0, 58, 33, 20, DateTimeKind.Utc).AddTicks(8594), false, "Todo Item 18", 1 },
                    { 19, new DateTime(2025, 11, 19, 0, 58, 33, 20, DateTimeKind.Utc).AddTicks(8599), false, "Todo Item 19", 1 },
                    { 20, new DateTime(2025, 11, 19, 0, 58, 33, 20, DateTimeKind.Utc).AddTicks(8605), false, "Todo Item 20", 1 }
                });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "Email", "Password", "PermitLimit", "RateLimitWindowInMinutes", "Salt", "Username" },
                values: new object[] { new DateTime(2025, 11, 19, 0, 58, 32, 869, DateTimeKind.Utc).AddTicks(685), "user1@example.com", "AN6YLIcG0+51BlsHfOi3ZK3W4KVfmsN7dPLGTwQLsdI=", 60, 5, "NsnBD1I1guDAdjG4lZckrA==", "user1" });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedOn", "Email", "Password", "PermitLimit", "RateLimitWindowInMinutes", "Salt", "Username" },
                values: new object[,]
                {
                    { 2, new DateTime(2025, 11, 19, 0, 58, 32, 876, DateTimeKind.Utc).AddTicks(9625), "user2@example.com", "LXwhZ6LLae6gfvTmv4rKWcmADa3ZEDKl0Fh5PsU9YUE=", 60, 5, "jxXBN/NymhpS345fHqnkVQ==", "user2" },
                    { 3, new DateTime(2025, 11, 19, 0, 58, 32, 884, DateTimeKind.Utc).AddTicks(9314), "user3@example.com", "htYrAmCaaCJzWEQWjxJROIhGBB1U2cFeC6X+wsA1xBo=", 60, 5, "jGQwJlTYmd9S8vJDa81WPQ==", "user3" },
                    { 4, new DateTime(2025, 11, 19, 0, 58, 32, 892, DateTimeKind.Utc).AddTicks(8780), "user4@example.com", "0GnJxhkoQyMYO2+nJu5YsH0dKp+1VVAehwqXtAHUMeM=", 60, 5, "+t0GHYdVs733ptn6yGj+vA==", "user4" },
                    { 5, new DateTime(2025, 11, 19, 0, 58, 32, 901, DateTimeKind.Utc).AddTicks(3214), "user5@example.com", "oVSDLirAe+lpcmNMYv5Ih7aDLmX80ZAB/PP355jUpzg=", 60, 5, "vIe0CFzUUowAC0WecDjtyg==", "user5" },
                    { 6, new DateTime(2025, 11, 19, 0, 58, 32, 909, DateTimeKind.Utc).AddTicks(1216), "user6@example.com", "e5WxSyXYk2dWfw+tbL9dXi0pUTBehYroEPr75DifyTc=", 60, 5, "6zRnS9CJUJQbbM8mvkvpjg==", "user6" },
                    { 7, new DateTime(2025, 11, 19, 0, 58, 32, 917, DateTimeKind.Utc).AddTicks(5204), "user7@example.com", "KNWNI94BqhMLEZAtMAxziEMb7RUqsTFYHNg7gmivMew=", 60, 5, "M62oclMUwaaizoI2Lf9JPg==", "user7" },
                    { 8, new DateTime(2025, 11, 19, 0, 58, 32, 925, DateTimeKind.Utc).AddTicks(3555), "user8@example.com", "tGLUBDJEaNpgBpAzJ/k/PV75WFRPZ97v40lh2XN2H0Q=", 60, 5, "Kv7qYLkTTh0BupAufN8cDw==", "user8" },
                    { 9, new DateTime(2025, 11, 19, 0, 58, 32, 933, DateTimeKind.Utc).AddTicks(3533), "user9@example.com", "D3vOHuvrcnugG4t3V9sAx+jAPu+m+d2oIwExxkIPPOk=", 60, 5, "U3UqmEtZ2dSSp4Eu0J0ndA==", "user9" },
                    { 10, new DateTime(2025, 11, 19, 0, 58, 32, 941, DateTimeKind.Utc).AddTicks(1601), "user10@example.com", "ezST9x6G4unnrUJBl7NTradgWSk8HUQ6HFugsyDzEJ8=", 60, 5, "bo6rShR96jIvNsLBvSAjDg==", "user10" },
                    { 11, new DateTime(2025, 11, 19, 0, 58, 32, 949, DateTimeKind.Utc).AddTicks(688), "user11@example.com", "fqw+Z+iYIueunfNQCjM6R8F9LLlQZ/5vWzThb/pq9AE=", 60, 5, "G0/PpqUxGB5x0uHDstZn9g==", "user11" },
                    { 12, new DateTime(2025, 11, 19, 0, 58, 32, 956, DateTimeKind.Utc).AddTicks(9861), "user12@example.com", "GnhquivNzj1Yk5mRE0J/MzwrrOT0+vEtuhW3KG5Z7tE=", 60, 5, "nQ782mnk8i6M8e2XEAyphg==", "user12" },
                    { 13, new DateTime(2025, 11, 19, 0, 58, 32, 964, DateTimeKind.Utc).AddTicks(8956), "user13@example.com", "H1xx5Z4nYHDtNEnFPdvxNNjWkwM+vMnZ199xB/+U3QU=", 60, 5, "qaK4CE/z714+WODy9sfDeA==", "user13" },
                    { 14, new DateTime(2025, 11, 19, 0, 58, 32, 972, DateTimeKind.Utc).AddTicks(7730), "user14@example.com", "FLV2KRFYaXs7NGFXmT0NqSoNwMoiU7LDxLjcw3AWKUI=", 60, 5, "AsuZ15QQrFfj3brX3A/T5A==", "user14" },
                    { 15, new DateTime(2025, 11, 19, 0, 58, 32, 980, DateTimeKind.Utc).AddTicks(9987), "user15@example.com", "/C53tD6/AzRgkGMna7f+0b5oLRWQxf7AUB74PYVgA9M=", 60, 5, "e94HOP5fyNmcNUTK6/BAQg==", "user15" },
                    { 16, new DateTime(2025, 11, 19, 0, 58, 32, 988, DateTimeKind.Utc).AddTicks(8567), "user16@example.com", "I2Llly2+nbQHgQHLZGtbN7+0y+zeQqyG2IxzOigYqI0=", 60, 5, "v28yZ48vQmxi0fcKEPMLzg==", "user16" },
                    { 17, new DateTime(2025, 11, 19, 0, 58, 32, 997, DateTimeKind.Utc).AddTicks(575), "user17@example.com", "sQDNH7W2ynRBUs4me4Ec6CkK66wtAqifjll4H4eyJOg=", 60, 5, "nKHqzLNm3VCRDlsp9A8WbQ==", "user17" },
                    { 18, new DateTime(2025, 11, 19, 0, 58, 33, 4, DateTimeKind.Utc).AddTicks(9057), "user18@example.com", "U7wUwWm/2fnMCHhvXs/+nnLxMPLI0FuI11K/iUsMN6s=", 60, 5, "sULx6Y0zwQrYNqsTRMtI9Q==", "user18" },
                    { 19, new DateTime(2025, 11, 19, 0, 58, 33, 12, DateTimeKind.Utc).AddTicks(9932), "user19@example.com", "FUKc6izKXoycZ3H3T8klmvO+PqcPytsSjb3R8tlpr7o=", 60, 5, "2YgokXOnyg7eTolchWTbFg==", "user19" },
                    { 20, new DateTime(2025, 11, 19, 0, 58, 33, 20, DateTimeKind.Utc).AddTicks(8203), "user20@example.com", "vkzrPnfMK1upOwepmXIbBvnu01o7K7x+u/zmuBA08+U=", 60, 5, "NUE7swqnWUjIRy8VSj8ILQ==", "user20" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "TodoItems",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TodoItems",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TodoItems",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "TodoItems",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "TodoItems",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "TodoItems",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "TodoItems",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "TodoItems",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "TodoItems",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "TodoItems",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "TodoItems",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "TodoItems",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "TodoItems",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "TodoItems",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "TodoItems",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "TodoItems",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "TodoItems",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "TodoItems",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "TodoItems",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DropColumn(
                name: "PermitLimit",
                table: "Users")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "UsersHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", null)
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "PeriodEnd")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "PeriodStart");

            migrationBuilder.DropColumn(
                name: "RateLimitWindowInMinutes",
                table: "Users")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "UsersHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", null)
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "PeriodEnd")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "PeriodStart");

            migrationBuilder.DropColumn(
                name: "Salt",
                table: "Users")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "UsersHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", null)
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "PeriodEnd")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "PeriodStart");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true)
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "UsersHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", null)
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "PeriodEnd")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "PeriodStart")
                .OldAnnotation("SqlServer:IsTemporal", true)
                .OldAnnotation("SqlServer:TemporalHistoryTableName", "UsersHistory")
                .OldAnnotation("SqlServer:TemporalHistoryTableSchema", null)
                .OldAnnotation("SqlServer:TemporalPeriodEndColumnName", "PeriodEnd")
                .OldAnnotation("SqlServer:TemporalPeriodStartColumnName", "PeriodStart");

            migrationBuilder.UpdateData(
                table: "TodoItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2021, 12, 1, 5, 47, 6, 969, DateTimeKind.Utc).AddTicks(6540));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedOn", "Email", "Password", "Username" },
                values: new object[] { new DateTime(2021, 12, 1, 5, 47, 6, 969, DateTimeKind.Utc).AddTicks(6423), "admin@example.com", "admin", "admin" });
        }
    }
}
