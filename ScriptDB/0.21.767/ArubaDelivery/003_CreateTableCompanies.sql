Use ArubaDelivery
GO
 
SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO
 
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Companies]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Companies](
        [ID] [INT] IDENTITY NOT NULL PRIMARY KEY,
        [Name] [NVARCHAR](100), 
	[Description] [NVARCHAR](100))

    INSERT INTO Companies (Name,Description) VALUES('Actalis','Actalis')    
END
GO

 
