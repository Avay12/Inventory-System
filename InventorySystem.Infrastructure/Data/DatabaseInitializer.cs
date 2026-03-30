using Dapper;
using InventorySystem.Infrastructure.Data;
using System.Data;

namespace InventorySystem.Infrastructure.Data;

public interface IDatabaseInitializer
{
    Task InitializeAsync();
}

public class DatabaseInitializer : IDatabaseInitializer
{
    private readonly ISqlConnectionFactory _connectionFactory;

    public DatabaseInitializer(ISqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task InitializeAsync()
    {
        using var connection = _connectionFactory.CreateConnection();
        
        // Simple table creation for Dapper demo
        // In real enterprise, use FluentMigrator or DbUp.
        
        const string sql = @"
            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Tenants')
            CREATE TABLE Tenants (
                Id UNIQUEIDENTIFIER PRIMARY KEY,
                Name NVARCHAR(100) NOT NULL,
                SubscriptionPlan NVARCHAR(50),
                IsActive BIT,
                CreatedAt DATETIME2 NOT NULL,
                UpdatedAt DATETIME2
            );

            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Categories')
            CREATE TABLE Categories (
                Id UNIQUEIDENTIFIER PRIMARY KEY,
                TenantId UNIQUEIDENTIFIER NOT NULL,
                Name NVARCHAR(100) NOT NULL,
                Description NVARCHAR(MAX),
                CreatedAt DATETIME2 NOT NULL,
                UpdatedAt DATETIME2
            );

            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Suppliers')
            CREATE TABLE Suppliers (
                Id UNIQUEIDENTIFIER PRIMARY KEY,
                TenantId UNIQUEIDENTIFIER NOT NULL,
                Name NVARCHAR(100) NOT NULL,
                ContactName NVARCHAR(100),
                Email NVARCHAR(100),
                Phone NVARCHAR(50),
                Address NVARCHAR(MAX),
                TaxId NVARCHAR(50),
                CreatedAt DATETIME2 NOT NULL,
                UpdatedAt DATETIME2
            );

            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Products')
            CREATE TABLE Products (
                Id UNIQUEIDENTIFIER PRIMARY KEY,
                TenantId UNIQUEIDENTIFIER NOT NULL,
                CategoryId UNIQUEIDENTIFIER NOT NULL,
                Name NVARCHAR(100) NOT NULL,
                Description NVARCHAR(MAX),
                Price DECIMAL(18,2) NOT NULL,
                Barcode NVARCHAR(50),
                Sku NVARCHAR(50),
                UnitOfMeasure INT NOT NULL,
                IsPerishable BIT NOT NULL,
                CurrentStockCount DECIMAL(18,2) NOT NULL,
                LowStockThreshold DECIMAL(18,2) DEFAULT 0 NOT NULL,
                ReorderLevel DECIMAL(18,2) DEFAULT 0 NOT NULL,
                SupplierId UNIQUEIDENTIFIER,
                CreatedAt DATETIME2 NOT NULL,
                UpdatedAt DATETIME2,
                CONSTRAINT FK_Products_Suppliers FOREIGN KEY (SupplierId) REFERENCES Suppliers(Id)
            );

            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Recipes')
            CREATE TABLE Recipes (
                Id UNIQUEIDENTIFIER PRIMARY KEY,
                TenantId UNIQUEIDENTIFIER NOT NULL,
                ProductId UNIQUEIDENTIFIER NOT NULL,
                Name NVARCHAR(100) NOT NULL,
                Description NVARCHAR(MAX),
                IsActive BIT NOT NULL DEFAULT 1,
                CreatedAt DATETIME2 NOT NULL,
                UpdatedAt DATETIME2,
                CONSTRAINT FK_Recipes_Products FOREIGN KEY (ProductId) REFERENCES Products(Id)
            );

            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'RecipeIngredients')
            CREATE TABLE RecipeIngredients (
                Id UNIQUEIDENTIFIER PRIMARY KEY,
                TenantId UNIQUEIDENTIFIER NOT NULL,
                RecipeId UNIQUEIDENTIFIER NOT NULL,
                ProductId UNIQUEIDENTIFIER NOT NULL,
                Quantity DECIMAL(18,2) NOT NULL,
                CreatedAt DATETIME2 NOT NULL,
                UpdatedAt DATETIME2,
                CONSTRAINT FK_RecipeIngredients_Recipes FOREIGN KEY (RecipeId) REFERENCES Recipes(Id),
                CONSTRAINT FK_RecipeIngredients_Products FOREIGN KEY (ProductId) REFERENCES Products(Id)
            );

            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'InventoryTransactions')
            CREATE TABLE InventoryTransactions (
                Id UNIQUEIDENTIFIER PRIMARY KEY,
                TenantId UNIQUEIDENTIFIER NOT NULL,
                ProductId UNIQUEIDENTIFIER NOT NULL,
                Type INT NOT NULL,
                Quantity DECIMAL(18,2) NOT NULL,
                Notes NVARCHAR(MAX),
                UserId UNIQUEIDENTIFIER NOT NULL,
                CreatedAt DATETIME2 NOT NULL
            );
        ";

        await connection.ExecuteAsync(sql);
    }
}
