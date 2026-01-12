USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceGetEntryBoundsStyles')
    DROP PROCEDURE [dbo].[PassiveInvoiceGetEntryBoundsStyles]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceGetEntryBoundsStyles]
AS
BEGIN
	SET NOCOUNT ON;

	SELECT EBS.PassiveInvoiceEntryBoundsStyleId, EBS.Name, EBS.IsLowerIncluded , EBS.IsUpperIncluded
	FROM PassiveInvoiceEntryBoundsStyles EBS
	ORDER BY EBS.PassiveInvoiceEntryBoundsStyleId
END
GO
