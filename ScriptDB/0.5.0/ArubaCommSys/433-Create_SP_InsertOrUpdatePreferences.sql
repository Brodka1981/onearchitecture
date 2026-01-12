SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertOrUpdatePreferences')
    DROP PROCEDURE dbo.[InsertOrUpdatePreferences]
GO


CREATE procedure [dbo].[InsertOrUpdatePreferences]
	@CustomerCode varchar(64),
	@Key varchar(64),
	@Value nvarchar(max)
As
Begin

	declare @CustomerID int
	select @CustomerID = SubjectID from CUST_Subjects where SubjectCode=@CustomerCode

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
COMMIT
GO
