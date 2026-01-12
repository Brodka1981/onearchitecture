---- GetNotificationParameters
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetNotificationParameters')
	EXEC('CREATE PROCEDURE dbo.GetNotificationParameters as set nocount on;')
GO

ALTER PROCEDURE [dbo].[GetNotificationParameters]
    @NotificationID int
AS
BEGIN
	SELECT Parameters.NotificationID,
	Parameters.ParameterName,
	Parameters.ParameterTypeID,
	Parameters.IsMandatory,
	Parameters.CreatedOnUtc,
	Parameters.CreatedBy,
	Parameters.ModifiedOnUtc,
	Parameters.ModifiedBy
	
    FROM [dbo].[Parameters] Parameters
    WHERE Parameters.NotificationID = @NotificationID
END
GO

-- GetNotificationID
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetNotificationID')
	EXEC('CREATE PROCEDURE dbo.GetNotificationID as set nocount on;')
GO

ALTER PROCEDURE [dbo].[GetNotificationID]
@CompanyID int,
@BrandID int,
@ProductID int,
@ProductFamilyID int,
@NotificationTypeID int
AS
BEGIN

SELECT Notification.NotificationID
  FROM [dbo].[Notification] 
 WHERE Notification.NotificationTypeID = @NotificationTypeID
  AND ((@CompanyID is not null and Notification.CompanyID = @CompanyID) 
	OR (@CompanyID is null and Notification.CompanyID is null)) 
 AND ((@BrandID is not null and Notification.BrandID = @BrandID) 
	OR (@BrandID is null and Notification.BrandID is null)) 
 AND ((ProductID is not null and Notification.ProductID = ProductID)
	OR (ProductID is null and Notification.ProductID is null)) 
 AND ((ProductFamilyID is not null and Notification.ProductFamilyID = ProductFamilyID) 
	OR (ProductFamilyID is null and Notification.ProductFamilyID is null)) 
    
END
GO

-- GetNotificationTemplate
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetNotificationTemplate')
	EXEC('CREATE PROCEDURE dbo.GetNotificationTemplate as set nocount on;')
GO

ALTER PROCEDURE [dbo].[GetNotificationTemplate]
    @NotificationID int, 
    @LanguageID int,
	@ChannelID int
AS 
BEGIN
	SET NOCOUNT ON;
    SELECT NotificationTemplate.NotificationID, NotificationTemplate.LanguageID, NotificationTemplate.ChannelID, NotificationTemplate.TemplateContent, NotificationTemplate.TemplateTitle, NotificationTemplate.MailFormat
	
    FROM [dbo].[NotificationTemplate] NotificationTemplate
    WHERE NotificationTemplate.NotificationID = @NotificationID
	AND NotificationTemplate.LanguageID = @LanguageID
	AND NotificationTemplate.ChannelID = @ChannelID
END
GO

-- InsertDeliverData
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertDeliverData')
	EXEC('CREATE PROCEDURE dbo.InsertDeliverData as set nocount on;')
GO

ALTER PROCEDURE [dbo].[InsertDeliverData]
	@ID uniqueidentifier,
	@NotificationEventID int, 
	@StatusID int = null, 
	@ChannelID int, 
	@Recipient varchar(254)	
AS
BEGIN

	INSERT INTO [dbo].[DeliverData]
		(ID, NotificationEventID, StatusID, ChannelID, Recipient)
	VALUES
		(@ID, @NotificationEventID, @StatusID, @ChannelID, @Recipient)
				
END
GO

-- UpdateDeliverDataStatus
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateDeliverDataStatus')
	EXEC('CREATE PROCEDURE dbo.UpdateDeliverDataStatus as set nocount on;')
GO

ALTER PROCEDURE [dbo].[UpdateDeliverDataStatus]
	@ID uniqueidentifier, 
	@StatusID int = null
AS
BEGIN

	UPDATE [dbo].[DeliverData]
	SET    [StatusID]=@StatusID
	WHERE [ID]=@ID
END 
GO
 
 -- InsertNotificationEventParameter
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertNotificationEventParameter')
	EXEC('CREATE PROCEDURE dbo.InsertNotificationEventParameter as set nocount on;')
GO

ALTER PROCEDURE [dbo].[InsertNotificationEventParameter]
	@NotificationEventID int,
	@NotificationID int, 
	@ParameterName nvarchar(50), 
	@ParameterValue nvarchar(50), 
	@CreatedOnUtc datetime,
	@CreatedBy varchar(64),
	@ModifiedOnUtc datetime,
	@ModifiedBy varchar(64)	
AS
BEGIN

	INSERT INTO [dbo].[NotificationEventParameters]
		(NotificationEventID, NotificationID, ParameterName, ParameterValue, CreatedOnUtc, CreatedBy, ModifiedOnUtc, ModifiedBy)
	VALUES
		(@NotificationEventID, @NotificationID, @ParameterName, @ParameterValue, @CreatedOnUtc, @CreatedBy, @ModifiedOnUtc, @ModifiedBy)

END
GO

 -- GetNotificationsEvent Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetNotificationsEvent')
	EXEC('CREATE PROCEDURE dbo.GetNotificationsEvent as set nocount on;')
GO

ALTER PROCEDURE [dbo].[GetNotificationsEvent]
		@CountOnly bit,
		@CustomerID int,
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
			  FROM [dbo].[NotificationEvent] as NotificationEvent inner join 
				   [dbo].[Notification] Notification on NotificationEvent.NotificationID=Notification.NotificationID  
			 WHERE (@CustomerID is null or NotificationEvent.CustomerID=@CustomerID) 
			   AND (@NotificationTypeID is null or Notification.NotificationTypeID=@NotificationTypeID)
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
					   NotificationEvent.CustomerID,NotificationEvent.NotifiedOnUtc,NotificationEvent.IsRead,
					   NotificationEvent.IsExpired,NotificationEvent.OrderID,Notification.ServiceTypeID,
					   NotificationEvent.ServiceID,Notification.Description,Notification.NotificationTypeID,
					   Notification.ProductFamilyID,Notification.ProductID,
					   ServiceTypes.ServiceTypeName,
					   ROW_NUMBER() OVER ( ORDER BY
											  CASE  WHEN @SortBy='NotifiedOnUtc' and @SortMode='asc' then NotificationEvent.NotifiedOnUtc END ASC,
											  CASE  WHEN @SortBy='NotifiedOnUtc' and @SortMode='desc' then NotificationEvent.NotifiedOnUtc END DESC																			  
											   ) AS RowNum
				  FROM [dbo].[NotificationEvent] as NotificationEvent inner join 
					   [dbo].[Notification] Notification on NotificationEvent.NotificationID=Notification.NotificationID left join				  
					   [dbo].[ServiceTypes] ServiceTypes on ServiceTypes.ServiceTypeID=Notification.ServiceTypeID 
				 WHERE (@CustomerID is null or NotificationEvent.CustomerID=@CustomerID) 
				   AND (@NotificationTypeID is null or Notification.NotificationTypeID=@NotificationTypeID)
				   AND (@ProductFamilyID is null or Notification.ProductFamilyID=@ProductFamilyID)
				   AND (@ProductID is null or Notification.ProductID=@ProductID)
				   AND (@ServiceTypeID is null or Notification.ServiceTypeID=@ServiceTypeID)
				   AND (@IsExpired is null or NotificationEvent.IsExpired=@IsExpired)
				   AND (@IsRead is null or NotificationEvent.IsRead=@IsRead)	  
		) as A left join
			[NotificationEventParameters] EventParameters 
				on EventParameters.NotificationEventID=A.NotificationEventID left join 
			   [dbo].[Parameters] Parameters on 
					EventParameters.NotificationID=Parameters.NotificationID and 
					EventParameters.ParameterName=Parameters.ParameterName left join
			   [dbo].[ParameterTypes] ParameterTypes on 
					ParameterTypes.ParameterTypeID=Parameters.ParameterTypeID
		where (@CurrentPage is null or (RowNum>=((@CurrentPage-1)*@PageSize)+1))
		  and (@CurrentPage is null or (RowNum<=((@CurrentPage)*@PageSize)))
		  and (@CountOnly is null or @CountOnly=0)		
		   	   
END
GO

--GetNotificationsEventParameters Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetNotificationsEventParameters')
	EXEC('CREATE PROCEDURE dbo.GetNotificationsEventParameters as set nocount on;')
GO

ALTER PROCEDURE [dbo].[GetNotificationsEventParameters]
@NotificationEventID int
AS
BEGIN
SELECT NotificationEventParameters.NotificationEventID,NotificationEventParameters.NotificationID, 
       NotificationEventParameters.ParameterName,NotificationEventParameters.ParameterValue,
       Parameters.ParameterTypeID,ParameterTypes.Description ParameterTypeDescription,Parameters.IsMandatory
  FROM ([dbo].[NotificationEventParameters] NotificationEventParameters inner join 
       [dbo].[Parameters] Parameters on 
			NotificationEventParameters.NotificationID=Parameters.NotificationID and 
			NotificationEventParameters.ParameterName=Parameters.ParameterName) inner join
	   [dbo].[ParameterTypes] ParameterTypes on 
	        ParameterTypes.ParameterTypeID=Parameters.ParameterTypeID
 WHERE NotificationEventParameters.NotificationEventID=@NotificationEventID   
   
END
GO

--InsertNotificationEvent Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertNotificationEvent')
	EXEC('CREATE PROCEDURE dbo.InsertNotificationEvent as set nocount on;')
GO

ALTER PROCEDURE [dbo].[InsertNotificationEvent]
	@NotificationID int, 
	@CompanyID int = null, 
	@CustomerID int, 
	@NotifiedOnUtc datetime, 
	@IsRead bit, 
	@IsExpired bit, 
	@OrderID int = null, 	
	@ServiceID int = null, 
	@CreatedOnUtc datetime = null, 
	@CreatedBy varchar(64) = null	
AS
BEGIN
	INSERT INTO [dbo].[NotificationEvent]
			(NotificationID, CompanyID, CustomerID, NotifiedOnUtc, IsRead, IsExpired, OrderID, ServiceID, CreatedOnUtc, CreatedBy)
	VALUES
		(@NotificationID, @CompanyID, @CustomerID, @NotifiedOnUtc, @IsRead, @IsExpired, @OrderID, @ServiceID, @CreatedOnUtc, @CreatedBy)
	
	select CAST(SCOPE_IDENTITY() AS INT) as 'NotificationEventID'
END
GO

--UpdateNotificationEvent Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateNotificationEvent')
	EXEC('CREATE PROCEDURE dbo.UpdateNotificationEvent as set nocount on;')
GO

ALTER PROCEDURE [dbo].[UpdateNotificationEvent]
	@NotificationEventID int,
	@NotificationID int,
	@CompanyID int,
	@CustomerID int,
	@NotifiedOnUtc datetime,
	@IsRead bit,
	@IsExpired bit,
	@OrderID int,
	@ServiceID int,
	@ModifiedBy varchar(64),
	@ModifiedOnUtc datetime
AS
BEGIN

	UPDATE [dbo].[NotificationEvent]
	SET    [NotificationID]=@NotificationID,
		   [CompanyID]=@CompanyID,
		   [CustomerID]=@CustomerID,
		   [NotifiedOnUtc]=@NotifiedOnUtc,
		   [IsRead]=@IsRead,
		   [IsExpired]=@IsExpired,
		   [OrderID]=@OrderID,	   
		   [ServiceID]=@ServiceID,
		   [ModifiedBy]=@ModifiedBy,
		   [ModifiedOnUtc]=@ModifiedOnUtc
	WHERE [NotificationEventID]=@NotificationEventID
END
GO

--UpdateNotificationEventAsExpired Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateNotificationEventAsExpired')
	EXEC('CREATE PROCEDURE dbo.UpdateNotificationEventAsExpired as set nocount on;')
GO

ALTER PROCEDURE [dbo].[UpdateNotificationEventAsExpired]
	@NotificationEventID int,
	@ModifiedBy varchar(64),
	@ModifiedOnUtc datetime

AS
BEGIN

	UPDATE [dbo].[NotificationEvent]
	   SET [IsExpired]=1,
	       [ReadOnUtc]=GETDATE(),
	       [ModifiedBy]=@ModifiedBy,
	       [ModifiedOnUtc]=@ModifiedOnUtc
	 WHERE [NotificationEventID]=@NotificationEventID
	 
END
GO

--UpdateNotificationEventAsRead Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateNotificationEventAsRead')
	EXEC('CREATE PROCEDURE dbo.UpdateNotificationEventAsRead as set nocount on;')
GO

ALTER PROCEDURE [dbo].[UpdateNotificationEventAsRead]
	@NotificationEventID int,
	@ModifiedBy varchar(64),
	@ModifiedOnUtc datetime

AS
BEGIN

	UPDATE [dbo].[NotificationEvent]
	   SET [IsRead]=1,
	       [ReadOnUtc]=GETDATE(),
	       [ModifiedBy]=@ModifiedBy,
	       [ModifiedOnUtc]=@ModifiedOnUtc
	 WHERE [NotificationEventID]=@NotificationEventID
	 
END
GO


--GetLanguageId Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetLanguageId]') AND type = N'P')
    EXEC('CREATE PROCEDURE dbo.[GetLanguageId] AS SET NOCOUNT ON;')
GO

ALTER PROCEDURE [dbo].[GetLanguageId]
	@IsoCode varchar(8)
AS
BEGIN

	SELECT	LanguageId
	FROM	Languages 
	WHERE	IsoCode = @IsoCode
	 
END
GO

