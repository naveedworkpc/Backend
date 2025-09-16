USE [amazonseller]
GO

-- Add audit columns to Component table
IF NOT EXISTS(SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Component]') AND name = 'CreatedBy')
BEGIN
    ALTER TABLE [dbo].[Component]
    ADD [CreatedBy] [nvarchar](128) NULL,
        [CreatedDate] [datetime] NULL,
        [UpdatedBy] [nvarchar](128) NULL,
        [UpdatedDate] [datetime] NULL
END
GO

-- Add audit columns to ComponentBundle table
IF NOT EXISTS(SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[ComponentBundle]') AND name = 'CreatedBy')
BEGIN
    ALTER TABLE [dbo].[ComponentBundle]
    ADD [CreatedBy] [nvarchar](128) NULL,
        [CreatedDate] [datetime] NULL,
        [UpdatedBy] [nvarchar](128) NULL,
        [UpdatedDate] [datetime] NULL
END
GO

-- Add audit columns to ComponentImages table
IF NOT EXISTS(SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[ComponentImages]') AND name = 'CreatedBy')
BEGIN
    ALTER TABLE [dbo].[ComponentImages]
    ALTER COLUMN [CreatedBy] [nvarchar](128) NULL
    ALTER TABLE [dbo].[ComponentImages]
    ALTER COLUMN [CreatedDate] [datetime] NULL
    ALTER TABLE [dbo].[ComponentImages]
    ALTER COLUMN [UpdatedBy] [nvarchar](128) NULL
    ALTER TABLE [dbo].[ComponentImages]
    ALTER COLUMN [UpdatedDate] [datetime] NULL
END
GO

-- Add audit columns to Priority table
IF NOT EXISTS(SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Priority]') AND name = 'CreatedBy')
BEGIN
    ALTER TABLE [dbo].[Priority]
    ADD [CreatedBy] [nvarchar](128) NULL,
        [CreatedDate] [datetime] NULL,
        [UpdatedBy] [nvarchar](128) NULL,
        [UpdatedDate] [datetime] NULL
END
GO

-- Add audit columns to Seller table
IF NOT EXISTS(SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Seller]') AND name = 'CreatedBy')
BEGIN
    ALTER TABLE [dbo].[Seller]
    ADD [CreatedBy] [nvarchar](128) NULL,
        [CreatedDate] [datetime] NULL,
        [UpdatedBy] [nvarchar](128) NULL,
        [UpdatedDate] [datetime] NULL
END
GO

-- Add audit columns to SKU table if not exists
IF NOT EXISTS(SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SKU]') AND name = 'CreatedBy')
BEGIN
    ALTER TABLE [dbo].[SKU]
    ADD [CreatedBy] [nvarchar](128) NULL,
        [CreatedDate] [datetime] NULL,
        [UpdatedBy] [nvarchar](128) NULL,
        [UpdatedDate] [datetime] NULL
END
GO

-- Add audit columns to SKUDetail table
IF NOT EXISTS(SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SKUDetail]') AND name = 'CreatedBy')
BEGIN
    ALTER TABLE [dbo].[SKUDetail]
    ADD [CreatedBy] [nvarchar](128) NULL,
        [CreatedDate] [datetime] NULL,
        [UpdatedBy] [nvarchar](128) NULL,
        [UpdatedDate] [datetime] NULL
END
GO

-- Add audit columns to Workflow table
IF NOT EXISTS(SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Workflow]') AND name = 'CreatedBy')
BEGIN
    ALTER TABLE [dbo].[Workflow]
    ADD [CreatedBy] [nvarchar](128) NULL,
        [CreatedDate] [datetime] NULL,
        [UpdatedBy] [nvarchar](128) NULL,
        [UpdatedDate] [datetime] NULL
END
GO

-- Add audit columns to Task table
IF NOT EXISTS(SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Task]') AND name = 'CreatedBy')
BEGIN
    ALTER TABLE [dbo].[Task]
    ALTER COLUMN [CreatedBy] [nvarchar](128) NULL
    ALTER TABLE [dbo].[Task]
    ALTER COLUMN [CreatedDate] [datetime] NULL
    ALTER TABLE [dbo].[Task]
    ALTER COLUMN [UpdatedBy] [nvarchar](128) NULL
    ALTER TABLE [dbo].[Task]
    ALTER COLUMN [UpdatedDate] [datetime] NULL
END
GO