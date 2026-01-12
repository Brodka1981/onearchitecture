use ArubaDelivery
go

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'ProcessOffice365Order')
	DROP PROCEDURE dbo.[ProcessOffice365Order]
GO


CREATE PROCEDURE [dbo].[ProcessOffice365Order]
	@ItemID int,
	@ServiceID int,
	@Quantity int,
	@Duration int,
	@IsRenew bit
AS
BEGIN
	begin tran
	
	select	top 1 ServiceID
	from	Office365Services with(updlock)
	where ServiceID = @ServiceID
	
	declare @processedItemID int
	
	Select top 1 @processedItemID = ItemID
	from ServiceItem
	where ServiceID = @ServiceID
	and ItemID = @ItemID
	
	if @processedItemID is null begin
		declare @ServiceStatusID int
		select @ServiceStatusID = ServiceStatusID
		from Services
		where ServiceID = @ServiceID
		
		if @IsRenew = 1 begin
			update Services
			Set ExpiresOnUtc = DateAdd(mm,@Duration,ExpiresOnUtc)
			where ServiceID = @ServiceID
			
			update Office365Services
			Set Duration = (Duration + @Duration)
			where ServiceID = @ServiceID
			
			INSERT INTO ServiceItem(ServiceID,ItemID,Processed)
			VALUES(@ServiceID,@ItemID,1)
		end
		else begin
			if @ServiceStatusID = 7 begin --Created
				update Services
				Set Quantity = (@Quantity) , ServiceStatusID = 8 --ToBeActivated
				where ServiceID = @ServiceID
				
				update Office365Services
				Set Duration = (@Duration)
				where ServiceID = @ServiceID
			end
			else begin
				update Services
				Set Quantity = (Quantity + @Quantity) , ServiceStatusID = 9 --ToBeUpgraded
				where ServiceID = @ServiceID
			end
			
			INSERT INTO ServiceItem(ServiceID,ItemID,Processed)
			VALUES(@ServiceID,@ItemID,0)
		end
	end
	
	commit

END
GO
