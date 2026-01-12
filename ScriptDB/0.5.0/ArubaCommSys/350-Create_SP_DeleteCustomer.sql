SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'DeleteCustomer')
    DROP PROCEDURE dbo.[DeleteCustomer]
GO


CREATE PROCEDURE [dbo].[DeleteCustomer]
	-- Add the parameters for the stored procedure here
	@CustomerCode varchar(64) 
AS
BEGIN
	declare @CustomerID int
	select @CustomerID = subjectID from CUST_Subjects where SubjectCode= @CustomerCode

	DELETE FROM [dbo].[CUST_SubjectIdentities]
	 WHERE [SubjectId] = @CustomerId

	DELETE FROM [dbo].[CUST_Subjects]
	 WHERE [SubjectId] = @CustomerId 
END





GO
COMMIT
GO
