-- Create Users Table
CREATE TABLE [dbo].[Users](
    [UserID] [int] IDENTITY(1,1) NOT NULL,
    [UserName] [nvarchar](100) NOT NULL,
    [Password] [nvarchar](100) NOT NULL,
    [StoreName] [nvarchar](100) NULL,
 CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED ([UserID] ASC)
) ON [PRIMARY]
GO

-- Create Suppliers Table
CREATE TABLE [dbo].[Suppliers](
    [SupplierID] [int] IDENTITY(1,1) NOT NULL,
    [SupplierName] [nvarchar](255) NOT NULL,
    [Phone] [nvarchar](50) NULL,
    [Email] [nvarchar](100) NULL,
    [Address] [nvarchar](max) NULL,
    [ContactPerson] [nvarchar](255) NULL,
 CONSTRAINT [PK_Suppliers] PRIMARY KEY CLUSTERED ([SupplierID] ASC)
) ON [PRIMARY]
GO

-- Create Categories Table
CREATE TABLE [dbo].[Categories](
    [CategoryID] [int] IDENTITY(1,1) NOT NULL,
    [CategoryName] [nvarchar](255) NOT NULL UNIQUE,
    [DateAdded] [datetime] NULL DEFAULT (getdate()),
 CONSTRAINT [PK_Categories] PRIMARY KEY CLUSTERED ([CategoryID] ASC)
) ON [PRIMARY]
GO

-- Create Products Table
CREATE TABLE [dbo].[Products](
    [ProductID] [int] IDENTITY(1,1) NOT NULL,
    [ProductName] [nvarchar](255) NOT NULL,
    [Description] [nvarchar](max) NULL,
    [SupplierID] [int] NOT NULL,
    [PurchasePrice] [decimal](18, 2) NOT NULL DEFAULT 0,
    [SalePrice] [decimal](18, 2) NOT NULL DEFAULT 0,
    [QuantityInStock] [int] NOT NULL DEFAULT 0,
    [ExpiryDate] [date] NULL,
    [Category] [nvarchar](255) NULL,
 CONSTRAINT [PK_Products] PRIMARY KEY CLUSTERED ([ProductID] ASC)
) ON [PRIMARY]
GO

-- Add Foreign key to Products
ALTER TABLE [dbo].[Products]  WITH CHECK ADD  CONSTRAINT [FK_Products_Suppliers] FOREIGN KEY([SupplierID])
REFERENCES [dbo].[Suppliers] ([SupplierID])
GO
ALTER TABLE [dbo].[Products] CHECK CONSTRAINT [FK_Products_Suppliers]
GO

-- Create Customers Table
CREATE TABLE [dbo].[Customers](
    [CustomerID] [int] IDENTITY(1,1) NOT NULL,
    [FullName] [nvarchar](255) NOT NULL,
    [Phone] [nvarchar](50) NULL,
    [Email] [nvarchar](100) NULL,
    [Address] [nvarchar](max) NULL,
    [RegistrationDate] [datetime] NULL DEFAULT (getdate()),
    [Balance] [decimal](18, 2) NULL DEFAULT 0,
    [BalanceIQD] [decimal](18, 2) NULL DEFAULT 0,
    [BalanceUSD] [decimal](18, 2) NULL DEFAULT 0,
 CONSTRAINT [PK_Customers] PRIMARY KEY CLUSTERED ([CustomerID] ASC)
) ON [PRIMARY]
GO

-- Create Invoices Table
CREATE TABLE [dbo].[Invoices](
    [InvoiceID] [int] IDENTITY(1,1) NOT NULL,
    [CustomerID] [int] NOT NULL,
    [InvoiceDate] [datetime] NOT NULL DEFAULT (getdate()),
    [TotalAmount] [decimal](18, 2) NOT NULL DEFAULT 0,
    [Status] [nvarchar](50) NULL DEFAULT 'Pending',
    [Currency] [nvarchar](10) NULL DEFAULT 'IQD',
 CONSTRAINT [PK_Invoices] PRIMARY KEY CLUSTERED ([InvoiceID] ASC)
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Invoices]  WITH CHECK ADD  CONSTRAINT [FK_Invoices_Customers] FOREIGN KEY([CustomerID])
REFERENCES [dbo].[Customers] ([CustomerID])
GO
ALTER TABLE [dbo].[Invoices] CHECK CONSTRAINT [FK_Invoices_Customers]
GO

-- Create InvoiceDetails Table
CREATE TABLE [dbo].[InvoiceDetails](
    [InvoiceDetailID] [int] IDENTITY(1,1) NOT NULL,
    [InvoiceID] [int] NOT NULL,
    [ProductID] [int] NOT NULL,
    [Quantity] [int] NOT NULL,
    [UnitPrice] [decimal](18, 2) NOT NULL,
    [Subtotal] [decimal](18, 2) NOT NULL,
 CONSTRAINT [PK_InvoiceDetails] PRIMARY KEY CLUSTERED ([InvoiceDetailID] ASC)
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[InvoiceDetails]  WITH CHECK ADD  CONSTRAINT [FK_InvoiceDetails_Invoices] FOREIGN KEY([InvoiceID])
REFERENCES [dbo].[Invoices] ([InvoiceID])
GO
ALTER TABLE [dbo].[InvoiceDetails]  WITH CHECK ADD  CONSTRAINT [FK_InvoiceDetails_Products] FOREIGN KEY([ProductID])
REFERENCES [dbo].[Products] ([ProductID])
GO

-- Create CustomerLedger Table
CREATE TABLE [dbo].[CustomerLedger](
    [LedgerID] [int] IDENTITY(1,1) NOT NULL,
    [CustomerID] [int] NOT NULL,
    [InvoiceID] [int] NULL,
    [EntryNumber] [int] NULL,
    [TranDate] [datetime] NOT NULL DEFAULT (getdate()),
    [Debit] [decimal](18, 2) NOT NULL DEFAULT 0,
    [Credit] [decimal](18, 2) NOT NULL DEFAULT 0,
    [Notes] [nvarchar](max) NULL,
    [SourceType] [nvarchar](50) NULL,
    [Currency] [nvarchar](10) NULL DEFAULT 'IQD',
 CONSTRAINT [PK_CustomerLedger] PRIMARY KEY CLUSTERED ([LedgerID] ASC)
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[CustomerLedger]  WITH CHECK ADD  CONSTRAINT [FK_CustomerLedger_Customers] FOREIGN KEY([CustomerID])
REFERENCES [dbo].[Customers] ([CustomerID])
GO


-- Insert Default User
INSERT INTO [dbo].[Users] ([UserName], [Password], [StoreName]) VALUES ('admin', '8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', 'متجر سهل')
GO
