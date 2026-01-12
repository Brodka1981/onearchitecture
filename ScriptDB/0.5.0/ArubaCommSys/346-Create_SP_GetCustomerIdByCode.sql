SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCustomerIdByCode')
    DROP PROCEDURE dbo.[GetCustomerIdByCode]
GO
create proc [dbo].GetCustomerIdByCode (
@CustomerCode varchar(64)
) as
	select	SubjectId 
	from	CUST_Subjects where SubjectTypeId=4 --customer
	AND SubjectCode = @CustomerCode




GO
COMMIT
GO
