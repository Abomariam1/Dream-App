using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zamzam.EF.Migrations
{
    /// <inheritdoc />
    public partial class AddGuidKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CityGuid",
                table: "Villages",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "OrderGuid",
                table: "SupplierOperations",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "SupplierGuid",
                table: "SupplierOperations",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeGuid",
                table: "SalesTeam",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "OrderGuid",
                table: "SalesTeam",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "CustomerGuid",
                table: "SaleOrders",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "CustomerGuid",
                table: "ReturnSaleOrders",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "PurchaseGuid",
                table: "ReturnPurchaseOrders",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "SupplierGuid",
                table: "ReturnPurchaseOrders",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "SupplierGuid",
                table: "PurchaseOrders",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeGuid",
                table: "Orders",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "ItemGuid",
                table: "OrderDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "OrderGuid",
                table: "OrderDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "CustomerGuid",
                table: "Maintenances",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "ItemGuid",
                table: "Maintenances",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "OrderGuid",
                table: "Maintenances",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "CandleGuid",
                table: "MaintenanceDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "CustomerGuid",
                table: "MaintenanceDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeGuid",
                table: "MaintenanceDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "MaintenanceGuid",
                table: "MaintenanceDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "ItemCategoryGuid",
                table: "Items",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "CustomerInstallmentGuid",
                table: "Installments",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeGuid",
                table: "Installments",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "CandleGuid",
                table: "FilterCandels",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "FilterGuid",
                table: "FilterCandels",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "DepartmentGuid",
                table: "Employees",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "VillageGuid",
                table: "Employees",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "VillageGuid",
                table: "Customers",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "CustomerGuid",
                table: "CustomerProplems",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "MaintenanceGuid",
                table: "CustomerMaintenances",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "CustomerGuid",
                table: "CustomerInstallments",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "CollectorGuid",
                table: "CollectorVillages",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "VillageGuid",
                table: "CollectorVillages",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "GovernorateGuid",
                table: "Cities",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CityGuid",
                table: "Villages");

            migrationBuilder.DropColumn(
                name: "OrderGuid",
                table: "SupplierOperations");

            migrationBuilder.DropColumn(
                name: "SupplierGuid",
                table: "SupplierOperations");

            migrationBuilder.DropColumn(
                name: "EmployeeGuid",
                table: "SalesTeam");

            migrationBuilder.DropColumn(
                name: "OrderGuid",
                table: "SalesTeam");

            migrationBuilder.DropColumn(
                name: "CustomerGuid",
                table: "SaleOrders");

            migrationBuilder.DropColumn(
                name: "CustomerGuid",
                table: "ReturnSaleOrders");

            migrationBuilder.DropColumn(
                name: "PurchaseGuid",
                table: "ReturnPurchaseOrders");

            migrationBuilder.DropColumn(
                name: "SupplierGuid",
                table: "ReturnPurchaseOrders");

            migrationBuilder.DropColumn(
                name: "SupplierGuid",
                table: "PurchaseOrders");

            migrationBuilder.DropColumn(
                name: "EmployeeGuid",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "ItemGuid",
                table: "OrderDetails");

            migrationBuilder.DropColumn(
                name: "OrderGuid",
                table: "OrderDetails");

            migrationBuilder.DropColumn(
                name: "CustomerGuid",
                table: "Maintenances");

            migrationBuilder.DropColumn(
                name: "ItemGuid",
                table: "Maintenances");

            migrationBuilder.DropColumn(
                name: "OrderGuid",
                table: "Maintenances");

            migrationBuilder.DropColumn(
                name: "CandleGuid",
                table: "MaintenanceDetails");

            migrationBuilder.DropColumn(
                name: "CustomerGuid",
                table: "MaintenanceDetails");

            migrationBuilder.DropColumn(
                name: "EmployeeGuid",
                table: "MaintenanceDetails");

            migrationBuilder.DropColumn(
                name: "MaintenanceGuid",
                table: "MaintenanceDetails");

            migrationBuilder.DropColumn(
                name: "ItemCategoryGuid",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "CustomerInstallmentGuid",
                table: "Installments");

            migrationBuilder.DropColumn(
                name: "EmployeeGuid",
                table: "Installments");

            migrationBuilder.DropColumn(
                name: "CandleGuid",
                table: "FilterCandels");

            migrationBuilder.DropColumn(
                name: "FilterGuid",
                table: "FilterCandels");

            migrationBuilder.DropColumn(
                name: "DepartmentGuid",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "VillageGuid",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "VillageGuid",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "CustomerGuid",
                table: "CustomerProplems");

            migrationBuilder.DropColumn(
                name: "MaintenanceGuid",
                table: "CustomerMaintenances");

            migrationBuilder.DropColumn(
                name: "CustomerGuid",
                table: "CustomerInstallments");

            migrationBuilder.DropColumn(
                name: "CollectorGuid",
                table: "CollectorVillages");

            migrationBuilder.DropColumn(
                name: "VillageGuid",
                table: "CollectorVillages");

            migrationBuilder.DropColumn(
                name: "GovernorateGuid",
                table: "Cities");
        }
    }
}
