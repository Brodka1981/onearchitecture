USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServices')
	DROP PROCEDURE [dbo].[GetFiberServices]
GO

CREATE PROCEDURE [dbo].[GetFiberServices]
(
    @OFResourceId VARCHAR(50) = NULL,
    @OFServiceId VARCHAR(50) = NULL,
    @Login VARCHAR(50) = NULL,
	@CustomerName NVARCHAR(150) = NULL,
	@ServiceIds VARCHAR(MAX) = NULL
)
AS
BEGIN

	SELECT
		FS.ServiceId,
		ISNULL(FS.BusinessName, FS.LastName) AS OwnerName,
		S.[Login]
	FROM FiberServices FS
	JOIN [Services] S ON S.ServiceID = FS.ServiceId
	WHERE
		(@OFResourceId IS NULL OR FS.OFResourceId = @OFResourceId)
		AND (@OFServiceId IS NULL OR FS.OFServiceId = @OFServiceId)
		AND (@Login IS NULL OR S.[Login] = @Login)
		AND (@CustomerName IS NULL OR FS.LastName LIKE '%' + @CustomerName + '%' OR FS.BusinessName LIKE '%' + @CustomerName + '%')
		AND (@ServiceIds IS NULL OR FS.ServiceId IN (SELECT CAST(Item AS INT) FROM dbo.fn_SplitString(@ServiceIds, ',')))
 
END