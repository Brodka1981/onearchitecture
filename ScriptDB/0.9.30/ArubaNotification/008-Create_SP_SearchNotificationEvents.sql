USE [ArubaNotification]
GO

/****** Object:  StoredProcedure [dbo].[GetNotificationsEvent]    Script Date: 09/25/2015 10:04:51 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SearchNotificationsEvent')
	DROP PROCEDURE dbo.SearchNotificationsEvent
GO

CREATE PROCEDURE [dbo].[SearchNotificationsEvent]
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
		@OrderCode varchar(100) = null,
		@ServiceID int = null,
		@IsCopy bit = null,
		@DeliveryID uniqueidentifier = null,	
		@TotRec INT = NULL OUTPUT
		
	AS
	BEGIN

	SELECT @TotRec=COUNT(*)
			  FROM [dbo].[NotificationEvent] as NotificationEvent inner join 
				   [dbo].[Notification] Notification on NotificationEvent.NotificationID=Notification.NotificationID
				   inner join [dbo].[DeliverData] D on NotificationEvent.NotificationEventID = D.NotificationEventID  
			 WHERE (@CustomerID is null or NotificationEvent.CustomerID=@CustomerID) 
			   AND (@NotificationTypeID is null or Notification.NotificationTypeID=@NotificationTypeID)
			   AND (@ProductFamilyID is null or Notification.ProductFamilyID=@ProductFamilyID)
			   AND (@ProductID is null or Notification.ProductID=@ProductID)
			   AND (@ServiceTypeID is null or Notification.ServiceTypeID=@ServiceTypeID)
			   AND (@IsExpired is null or NotificationEvent.IsExpired=@IsExpired)
			   AND (@IsRead is null or NotificationEvent.IsRead=@IsRead)
			   AND (@OrderCode is null or NotificationEvent.OrderCode = @OrderCode)
			   AND (@ServiceID is null or NotificationEvent.ServiceID = @ServiceID)
			   AND (@IsCopy is null or D.IsCopy = @IsCopy)
			   AND (@DeliveryID is null or D.ID = @DeliveryID)

		select A.*  
		  from(
				 SELECT NotificationEvent.NotificationEventID,Notification.NotificationID,NotificationEvent.CompanyID,
					   NotificationEvent.CustomerID,NotificationEvent.NotifiedOnUtc,NotificationEvent.IsRead,
					   NotificationEvent.IsExpired,NotificationEvent.OrderID,Notification.ServiceTypeID,
					   NotificationEvent.ServiceID,Notification.Description,Notification.NotificationTypeID,
					   Notification.ProductFamilyID,Notification.ProductID,
					   ServiceTypes.ServiceTypeName, D.IsCopy, d.Recipient, D.Sender, D.Title, D.StatusID, D.ID as DeliveryID, NotificationEvent.OrderCode ,
					   ROW_NUMBER() OVER ( ORDER BY
											  CASE  WHEN @SortBy='NotifiedOnUtc' and @SortMode='asc' then NotificationEvent.NotifiedOnUtc END ASC,
											  CASE  WHEN @SortBy='NotifiedOnUtc' and @SortMode='desc' then NotificationEvent.NotifiedOnUtc END DESC																			  
											   ) AS RowNum
				  FROM [dbo].[NotificationEvent] as NotificationEvent inner join 
					   [dbo].[Notification] Notification on NotificationEvent.NotificationID=Notification.NotificationID left join				  
					   [dbo].[ServiceTypes] ServiceTypes on ServiceTypes.ServiceTypeID=Notification.ServiceTypeID 
					   inner join [dbo].[DeliverData] D on NotificationEvent.NotificationEventID = D.NotificationEventID
				 WHERE (@CustomerID is null or NotificationEvent.CustomerID=@CustomerID) 
				   AND (@NotificationTypeID is null or Notification.NotificationTypeID=@NotificationTypeID)
				   AND (@ProductFamilyID is null or Notification.ProductFamilyID=@ProductFamilyID)
				   AND (@ProductID is null or Notification.ProductID=@ProductID)
				   AND (@ServiceTypeID is null or Notification.ServiceTypeID=@ServiceTypeID)
				   AND (@IsExpired is null or NotificationEvent.IsExpired=@IsExpired)
				   AND (@IsRead is null or NotificationEvent.IsRead=@IsRead)
				   AND (@OrderCode is null or NotificationEvent.OrderCode = @OrderCode)
					AND (@ServiceID is null or NotificationEvent.ServiceID = @ServiceID)
					AND (@IsCopy is null or D.IsCopy = @IsCopy)
					AND (@DeliveryID is null or D.ID = @DeliveryID)	  
		) as A 
		where (@CurrentPage is null or (RowNum>=((@CurrentPage)*@PageSize)+1))
		  and (@CurrentPage is null or (RowNum<=((@CurrentPage+1)*@PageSize)))
		  and (@CountOnly is null or @CountOnly=0)		
		   	   
END

GO


