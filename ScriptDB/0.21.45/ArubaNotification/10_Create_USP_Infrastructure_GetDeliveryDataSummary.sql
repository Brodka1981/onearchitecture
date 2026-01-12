USE [ArubaNotification]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Infrastructure_GetDeliveryDataSummary')
	DROP PROCEDURE [dbo].USP_Infrastructure_GetDeliveryDataSummary
GO


CREATE PROCEDURE [dbo].[USP_Infrastructure_GetDeliveryDataSummary]
AS
BEGIN

	SELECT StatusID, COUNT(*) AS Total
	  FROM DeliverData WITH(NOLOCK)
	 GROUP BY StatusID 

END
GO

COMMIT TRAN
