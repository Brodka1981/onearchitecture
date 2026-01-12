USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceParentalControlFilters')
BEGIN

    CREATE TABLE FiberServiceParentalControlFilters
    (
        ParentalControlFilterId INT NOT NULL,
        [Description] NVARCHAR(255) NOT NULL
    CONSTRAINT PK_FiberServiceParentalControlFilters PRIMARY KEY CLUSTERED (ParentalControlFilterId ASC)
    )

END