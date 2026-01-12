SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCustomerLoginByCode')
    DROP PROCEDURE dbo.[GetCustomerLoginByCode]
GO
CREATE PROCEDURE [dbo].[GetCustomerLoginByCode]
(
	@CustomerCode VARCHAR(64)
)
AS
BEGIN
	SELECT [UserName]
	FROM [dbo].[CUST_Subjects]
	WHERE [SubjectTypeId] = 4 AND UPPER([SubjectCode]) = UPPER(@CustomerCode)
END
GO
COMMIT
GO
