SET XACT_ABORT ON
BEGIN TRAN
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[InsertOrUpdatePreferences]') AND type = N'P')
    EXEC('CREATE PROCEDURE dbo.[InsertOrUpdatePreferences] AS SET NOCOUNT ON;')
GO

ALTER procedure [dbo].[InsertOrUpdatePreferences]
@CustomerID int,
@Key varchar(64),
@Value nvarchar(max)
As
Begin

    IF NOT EXISTS(SELECT * FROM [dbo].[CUST_Preferences] WHERE [CustomerID]=@CustomerID and [Key]=@Key)
		BEGIN
			INSERT INTO [CUST_Preferences] ([CustomerID],[Key],[Value])
			VALUES (@CustomerID,@Key,@Value)
		END
	ELSE
		BEGIN
			UPDATE [CUST_Preferences] 			
			   SET [Value]=@Value
			 WHERE [CustomerID]=@CustomerID
			   AND [Key]=@Key
		END
	
END


GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetPreferences]') AND type = N'P')
    EXEC('CREATE PROCEDURE dbo.[GetPreferences] AS SET NOCOUNT ON;')
GO

ALTER procedure [dbo].[GetPreferences]
@CustomerID int
As
Begin

	select [Key],[Value]
	  from [CUST_Preferences]
	 where CustomerID=@CustomerID

END

GO
COMMIT
GO