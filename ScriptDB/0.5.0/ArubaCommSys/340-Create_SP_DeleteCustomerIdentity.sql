SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'DeleteCustomerIdentity')
    DROP PROCEDURE dbo.[DeleteCustomerIdentity]
GO

CREATE PROCEDURE [dbo].[DeleteCustomerIdentity]
	-- Add the parameters for the stored procedure here
	@CustomerIdentityId int 
AS
BEGIN
	DELETE FROM [dbo].[CUST_SubjectIdentities]
	 WHERE [SubjectIdentityId] = @CustomerIdentityId
END





GO
COMMIT
GO
