use ArubaDelivery

GO

IF NOT EXISTS ( SELECT *
				FROM sys.columns
				WHERE object_id = OBJECT_ID(N'[dbo].[Office365AvailableDomains]')
				AND name = 'Sorting')
BEGIN

alter table Office365AvailableDomains
add Sorting int null

end



