USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'GetStatusesByServiceIDs') AND type IN (N'P')) 
BEGIN
	DROP PROCEDURE [dbo].[GetStatusesByServiceIDs]
END
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[GetStatusesByServiceIDs]
(
	@ServiceIDs varchar(max)
)
AS
BEGIN
	
	SELECT s.[ServiceID], ss.[ServiceStatusID], ss.[Name] 
		FROM [ServiceStatuses] ss
		Inner Join [Services] s on ss.ServiceStatusID = s.ServiceStatusID
		WHERE s.ServiceID IN (SELECT Item FROM dbo.fn_SplitString(@ServiceIDs, ','))
	GROUP BY s.[ServiceID], ss.[ServiceStatusID], ss.[Name]

END

GO