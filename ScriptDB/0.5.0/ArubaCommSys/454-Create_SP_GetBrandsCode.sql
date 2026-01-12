SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetBrandsCode')
    DROP PROCEDURE dbo.[GetBrandsCode]
GO

CREATE PROCEDURE [dbo].[GetBrandsCode]
AS
BEGIN
	
	SELECT UPPER(BrandCode) AS BrandCode, UPPER(SubjectCode) AS CompanyCode
	FROM COMM_Brands b
	JOIN CUST_Subjects s ON s.SubjectID = b.OwnerSubjectID 

END




GO
COMMIT
GO
