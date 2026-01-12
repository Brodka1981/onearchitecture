SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetAllProductProvisioningTypes')
    DROP PROCEDURE dbo.[GetAllProductProvisioningTypes]
GO

CREATE PROCEDURE [dbo].[GetAllProductProvisioningTypes]
	@ProductCode NVARCHAR(50)
AS
BEGIN
	SELECT p.ProductID,		
	       t.PrevisioningTypeID,
	       UPPER(p.ProductCode) AS ProductCode
	  FROM dbo.COMM_ProductsPrevisioningTypes t
	       inner join dbo.COMM_Products p on t.ProductID=p.ProductID
         WHERE (@ProductCode is null or UPPER(p.ProductCode)=UPPER(@ProductCode))
END




GO
COMMIT
GO
