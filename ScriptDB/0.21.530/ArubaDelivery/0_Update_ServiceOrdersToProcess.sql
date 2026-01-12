USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

UPDATE  sots
		SET   [InProcessing] = 0
			, [Processed] = 1
			, [ProcessedDate] = GETUTCDATE()
  FROM ServiceOrdersToProcess sots
  join Office365Services o365 on o365.ServiceId = sots.ServiceId
  join Services s on o365.serviceid = s.serviceid
  where servicestatusid = 10 and Processed <> 1

GO