/*
    Customer Management - database schema
    Target: SQL Server 2019+ / Azure SQL / LocalDB

    The script is idempotent: it can be executed multiple times and will only
    create the objects that do not exist yet.
*/

IF DB_ID(N'CustomerManagement') IS NULL
BEGIN
    CREATE DATABASE [CustomerManagement];
END
GO

USE [CustomerManagement];
GO

IF OBJECT_ID(N'dbo.CustomerTypes', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CustomerTypes
    (
        Id          INT IDENTITY(1, 1) NOT NULL,
        Description NVARCHAR(70)       NOT NULL,

        CONSTRAINT PK_CustomerTypes PRIMARY KEY CLUSTERED (Id),
        CONSTRAINT UQ_CustomerTypes_Description UNIQUE (Description)
    );
END
GO

IF OBJECT_ID(N'dbo.Customers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Customers
    (
        Id             INT IDENTITY(1, 1) NOT NULL,
        Name           NVARCHAR(70)       NOT NULL,
        Address        NVARCHAR(120)      NOT NULL CONSTRAINT DF_Customers_Address DEFAULT (N''),
        IsActive       BIT                NOT NULL CONSTRAINT DF_Customers_IsActive DEFAULT (1),
        CustomerTypeId INT                NOT NULL,

        CONSTRAINT PK_Customers PRIMARY KEY CLUSTERED (Id),
        CONSTRAINT FK_Customers_CustomerTypes FOREIGN KEY (CustomerTypeId)
            REFERENCES dbo.CustomerTypes (Id)
    );

    CREATE NONCLUSTERED INDEX IX_Customers_CustomerTypeId ON dbo.Customers (CustomerTypeId);
END
GO

IF OBJECT_ID(N'dbo.Invoices', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Invoices
    (
        Id           INT IDENTITY(1, 1) NOT NULL,
        CustomerId   INT                NOT NULL,
        CreatedAtUtc DATETIME2(0)       NOT NULL CONSTRAINT DF_Invoices_CreatedAtUtc DEFAULT (SYSUTCDATETIME()),
        SubTotal     DECIMAL(18, 2)     NOT NULL,
        TaxTotal     DECIMAL(18, 2)     NOT NULL,
        Total        DECIMAL(18, 2)     NOT NULL,

        CONSTRAINT PK_Invoices PRIMARY KEY CLUSTERED (Id),
        CONSTRAINT FK_Invoices_Customers FOREIGN KEY (CustomerId)
            REFERENCES dbo.Customers (Id)
    );

    CREATE NONCLUSTERED INDEX IX_Invoices_CustomerId ON dbo.Invoices (CustomerId);
END
GO

IF OBJECT_ID(N'dbo.InvoiceLines', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.InvoiceLines
    (
        Id            INT IDENTITY(1, 1) NOT NULL,
        InvoiceId     INT                NOT NULL,
        ItemCode      NVARCHAR(20)       NOT NULL,
        Quantity      INT                NOT NULL,
        UnitPrice     DECIMAL(18, 2)     NOT NULL,
        TaxPercentage DECIMAL(5, 2)      NOT NULL,
        SubTotal      DECIMAL(18, 2)     NOT NULL,
        TaxAmount     DECIMAL(18, 2)     NOT NULL,
        Total         DECIMAL(18, 2)     NOT NULL,

        CONSTRAINT PK_InvoiceLines PRIMARY KEY CLUSTERED (Id),
        CONSTRAINT FK_InvoiceLines_Invoices FOREIGN KEY (InvoiceId)
            REFERENCES dbo.Invoices (Id) ON DELETE CASCADE,
        CONSTRAINT CK_InvoiceLines_Quantity CHECK (Quantity > 0),
        CONSTRAINT CK_InvoiceLines_UnitPrice CHECK (UnitPrice >= 0),
        CONSTRAINT CK_InvoiceLines_TaxPercentage CHECK (TaxPercentage BETWEEN 0 AND 100)
    );

    CREATE NONCLUSTERED INDEX IX_InvoiceLines_InvoiceId ON dbo.InvoiceLines (InvoiceId);
END
GO

/* Seed data */
IF NOT EXISTS (SELECT 1 FROM dbo.CustomerTypes)
BEGIN
    INSERT INTO dbo.CustomerTypes (Description)
    VALUES (N'Retail'), (N'Wholesale'), (N'Corporate');
END
GO
