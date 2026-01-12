SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCustomerLanguage')
    DROP PROCEDURE dbo.[GetCustomerLanguage]
GO


CREATE procedure [dbo].[GetCustomerLanguage]
	@CustomerCode varchar(64) 
AS
BEGIN
	declare @Language nvarchar(2) 
	declare @CustomerID int
	select @CustomerID = subjectID from CUST_Subjects where SubjectCode= @CustomerCode

	SELECT	@Language = Value 
	FROM	CUST_Preferences
	WHERE	[CustomerID] = @CustomerId and [Key] = 'Language'
				
	IF @Language is null
	BEGIN
		SELECT	@Language = DefaultLanguage
		FROM	COMM_Brands as brands
		JOIN	CUST_Subjects as cust
		ON		cust.SubjectId = @CustomerId
		WHERE	brands.BrandId = cust.ParentSubjectBrandId	
	END
	
	SELECT @Language
END





GO
COMMIT
GO
