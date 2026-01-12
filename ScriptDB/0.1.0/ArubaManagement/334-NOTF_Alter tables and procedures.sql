SET XACT_ABORT ON
BEGIN TRANSACTION
	IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[NOTF_Notification]') AND type = N'U')
		BEGIN
			IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE column_name = N'ServiceTypeID' AND table_name = N'NOTF_Notification')
			BEGIN
				ALTER TABLE [dbo].[NOTF_Notification] ADD [ServiceTypeID] [int] NULL
			END
		END
	GO
	
	IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[NOTF_NotificationEvent]') AND type = N'U')
	BEGIN
		IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE column_name = N'ServiceTypeID' AND table_name = N'NOTF_NotificationEvent')
		BEGIN
			ALTER TABLE [dbo].[NOTF_NotificationEvent] DROP COLUMN [ServiceTypeID]		
		END
	END
		
	-- STORED PROCEDURE 1
	IF EXISTS (SELECT * FROM sys.procedures WHERE name = N'GetNotificationsEvent')
	BEGIN
		DROP PROC [GetNotificationsEvent]
	END
	GO 
		
	CREATE PROCEDURE [dbo].[GetNotificationsEvent]
	@NotificationTypeID int,
	@ProductFamilyID int,
	@ProductID int,
	@ServiceTypeID int,
	@IsExpired bit,
	@IsRead bit
	AS
	BEGIN
	SELECT NotificationEventID,Notification.NotificationID,NotificationEvent.CompanyID,
		   NotificationEvent.UserID,NotificationEvent.NotifiedOnUtc,NotificationEvent.IsRead,
		   NotificationEvent.IsExpired,NotificationEvent.OrderID,Notification.ServiceTypeID,
		   NotificationEvent.ServiceID,Notification.Description,Notification.NotificationTypeID,
		   Notification.ProductFamilyID,Notification.ProductID,
		   Services.ServiceName,ServiceTypes.ServiceTypeName
	  FROM (([dbo].[NOTF_NotificationEvent] as NotificationEvent inner join 
		   [dbo].[NOTF_Notification] Notification on NotificationEvent.NotificationID=Notification.NotificationID) left join
		   [dbo].[SERV_Services] Services on Services.ServiceID=NotificationEvent.ServiceID) left join
		   [dbo].[SERV_ServiceTypes] ServiceTypes on ServiceTypes.ServiceTypeID=Notification.ServiceTypeID
	 WHERE (@NotificationTypeID is null or Notification.NotificationTypeID=@NotificationTypeID)
	   AND (@ProductFamilyID is null or Notification.ProductFamilyID=@ProductFamilyID)
	   AND (@ProductID is null or Notification.ProductID=@ProductID)
	   AND (@ServiceTypeID is null or Notification.ServiceTypeID=@ServiceTypeID)
	   AND (@IsExpired is null or NotificationEvent.IsExpired=@IsExpired)
	   AND (@IsRead is null or NotificationEvent.IsRead=@IsRead)
	   
	   
	END
	GO 
	
	-- STORED PROCEDURE 2
	IF EXISTS (SELECT * FROM sys.procedures WHERE name = N'UpdateNotificationEvent')
	BEGIN
		DROP PROC [UpdateNotificationEvent]
	END
	GO 
	
	CREATE PROCEDURE [dbo].[UpdateNotificationEvent]
	@NotificationEventID int,
	@NotificationID int,
	@CompanyID int,
	@UserID int,
	@NotifiedOnUtc datetime,
	@IsRead bit,
	@IsExpired bit,
	@OrderID int,
	@ServiceID int,
	@ModifiedBy varchar(64),
	@ModifiedOnUtc datetime
	AS
	BEGIN

	UPDATE [dbo].[NOTF_NotificationEvent]
	SET    [NotificationID]=@NotificationID,
		   [CompanyID]=@CompanyID,
		   [UserID]=@UserID,
		   [NotifiedOnUtc]=@NotifiedOnUtc,
		   [IsRead]=@IsRead,
		   [IsExpired]=@IsExpired,
		   [OrderID]=@OrderID,
		   [ServiceID]=@ServiceID,
		   [ModifiedBy]=@ModifiedBy,
		   [ModifiedOnUtc]=@ModifiedOnUtc
	WHERE [NotificationEventID]=@NotificationEventID
	END
	
	-- STORED PROCEDURE 3
	IF EXISTS (SELECT * FROM sys.procedures WHERE name = N'GetNotificationsEventPag')
	BEGIN
		DROP PROC [GetNotificationsEventPag]
	END
	GO 
		
	CREATE PROCEDURE [dbo].[GetNotificationsEventPag]
		@NotificationTypeID int,
		@ProductFamilyID int,
		@ProductID int,
		@ServiceTypeID int,
		@IsExpired bit,
		@IsRead bit,
		@SortBy varchar(50),
		@SortMode varchar(50),
		@CurrentPage int,
		@PageSize int,	
		@TotRec INT = NULL OUTPUT
		
	AS
	BEGIN


	SELECT @TotRec=COUNT(*)
			  FROM [dbo].[NOTF_NotificationEvent] as NotificationEvent inner join 
				   [dbo].[NOTF_Notification] Notification on NotificationEvent.NotificationID=Notification.NotificationID  
			 WHERE (@NotificationTypeID is null or Notification.NotificationTypeID=@NotificationTypeID)
			   AND (@ProductFamilyID is null or Notification.ProductFamilyID=@ProductFamilyID)
			   AND (@ProductID is null or Notification.ProductID=@ProductID)
			   AND (@ServiceTypeID is null or Notification.ServiceTypeID=@ServiceTypeID)
			   AND (@IsExpired is null or NotificationEvent.IsExpired=@IsExpired)
			   AND (@IsRead is null or NotificationEvent.IsRead=@IsRead)


	select A.*,EventParameters.NotificationEventID Par_NotificationEventID,
		   EventParameters.ParameterName Par_ParameterName,EventParameters.ParameterValue Par_ParameterValue,
		   Parameters.IsMandatory Par_IsMandatory,ParameterTypes.ParameterTypeID Par_ParameterTypeID,
		   ParameterTypes.Description Par_ParameterTypeDescription	  
	  from(
			 SELECT NotificationEventID,Notification.NotificationID,NotificationEvent.CompanyID,
				   NotificationEvent.UserID,NotificationEvent.NotifiedOnUtc,NotificationEvent.IsRead,
				   NotificationEvent.IsExpired,NotificationEvent.OrderID,Notification.ServiceTypeID,
				   NotificationEvent.ServiceID,Notification.Description,Notification.NotificationTypeID,
				   Notification.ProductFamilyID,Notification.ProductID,
				   Services.ServiceName,ServiceTypes.ServiceTypeName,
				   ROW_NUMBER() OVER ( ORDER BY
										  CASE  WHEN @SortBy='NotifiedOnUtc' and @SortMode='asc' then NotificationEvent.NotifiedOnUtc END ASC,
										  CASE  WHEN @SortBy='NotifiedOnUtc' and @SortMode='desc' then NotificationEvent.NotifiedOnUtc END DESC																			  
										   ) AS RowNum
			  FROM [dbo].[NOTF_NotificationEvent] as NotificationEvent inner join 
				   [dbo].[NOTF_Notification] Notification on NotificationEvent.NotificationID=Notification.NotificationID left join
				   [dbo].[SERV_Services] Services on Services.ServiceID=NotificationEvent.ServiceID left join
				   [dbo].[SERV_ServiceTypes] ServiceTypes on ServiceTypes.ServiceTypeID=Notification.ServiceTypeID 
			 WHERE (@NotificationTypeID is null or Notification.NotificationTypeID=@NotificationTypeID)
			   AND (@ProductFamilyID is null or Notification.ProductFamilyID=@ProductFamilyID)
			   AND (@ProductID is null or Notification.ProductID=@ProductID)
			   AND (@ServiceTypeID is null or Notification.ServiceTypeID=@ServiceTypeID)
			   AND (@IsExpired is null or NotificationEvent.IsExpired=@IsExpired)
			   AND (@IsRead is null or NotificationEvent.IsRead=@IsRead)	  
	) as A left join
		[NOTF_NotificationEventParameters] EventParameters 
			on EventParameters.NotificationEventID=A.NotificationEventID left join 
		   [dbo].[NOTF_Parameters] Parameters on 
				EventParameters.NotificationID=Parameters.NotificationID and 
				EventParameters.ParameterName=Parameters.ParameterName left join
		   [dbo].[NOTF_ParameterTypes] ParameterTypes on 
				ParameterTypes.ParameterTypeID=Parameters.ParameterTypeID
	where (@CurrentPage is null or (RowNum>=((@CurrentPage-1)*@PageSize)+1))
	  and (@CurrentPage is null or (RowNum<=((@CurrentPage)*@PageSize)))
	   
	END
COMMIT
GO