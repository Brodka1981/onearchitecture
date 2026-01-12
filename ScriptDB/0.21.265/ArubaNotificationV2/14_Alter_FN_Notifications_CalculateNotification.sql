SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'TF' AND name = 'FN_Notifications_CalculateNotification')
	DROP FUNCTION [dbo].[FN_Notifications_CalculateNotification]
GO

CREATE FUNCTION [dbo].[FN_Notifications_CalculateNotification] (
	@ServiceTypeID INT,
	@NotificationTypeID INT,
	@ChannelIDs VARCHAR(500)
)
RETURNS @Tbl_Notifications TABLE([ServiceTypeID] INT, [NotificationID] INT, [ChannelID] INT, [CertificationTypeID] INT)
AS
BEGIN
	
	/*
	Restituisce l'elenco di NotificationID da usare in base alla presenza di Template Attivi
	per il ServiceTypeID, NotificationTypeID e ChannelID indicati.
	In caso di Template mancante usa il ServiceType _COMMON_ (ServiceTypeID = 0)
	*/

	DECLARE @temp TABLE([ServiceTypeID] INT, [NotificationID] INT, [ChannelID] INT, [CertificationTypeID] INT)
	  INSERT INTO @temp ([ServiceTypeID], [NotificationID], [ChannelID], [CertificationTypeID])
		  SELECT [ServiceTypeID], [NotificationID], [ChannelID], [CertificationTypeID]
			FROM (
					  SELECT  
							  n.[ServiceTypeID]
							 ,n.[NotificationID]
							 ,t.[ChannelID]
							 ,n.[CertificationTypeID]
						FROM    [Notifications] n
				  INNER JOIN    [NotificationTemplates] t 
						  ON  t.[NotificationID] = n.[NotificationID]
						 AND  t.[StatusID] != 4 /* Deleted */
				  INNER JOIN    (SELECT CAST(ID AS INT) AS [ChannelID] 
								   FROM fnSplitter(@ChannelIDs, '|')
								) c
						  ON  c.[ChannelID] = t.[ChannelID]
					   WHERE (n.[ServiceTypeID] = @ServiceTypeID
						  OR  n.[ServiceTypeID] = 0 /* _COMMON_ ServiceType */)
						 AND  n.[NotificationTypeID] = @NotificationTypeID
					GROUP BY  n.[ServiceTypeID], n.[NotificationID], t.[ChannelID], n.[CertificationTypeID]
				 ) AS q
		ORDER BY q.[ServiceTypeID] DESC, q.[ChannelID], q.[CertificationTypeID]


	INSERT INTO @Tbl_Notifications([ServiceTypeID], [NotificationID], [ChannelID], [CertificationTypeID])
	  SELECT  [ServiceTypeID]
			 ,[NotificationID]
			 ,[ChannelID]
			 ,[CertificationTypeID]
		FROM  @temp t
	   WHERE  [ServiceTypeID] = (
				  SELECT TOP 1
						 [ServiceTypeID] 
					FROM @temp 
				   WHERE [ChannelID] = t.[ChannelID]
			  )

	RETURN;
END
GO

COMMIT TRAN
GO
