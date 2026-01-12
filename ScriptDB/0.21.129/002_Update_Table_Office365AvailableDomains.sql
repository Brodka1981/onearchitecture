use ArubaDelivery

GO

IF NOT EXISTS ( SELECT *
				FROM Office365AvailableDomains
				WHERE DomainName = '365.cloud')
BEGIN

INSERT INTO Office365AvailableDomains VALUES (4, 1, '365.cloud', 1)

end

update Office365AvailableDomains set Sorting=2 where DomainName='arubaoffice.it'
GO

update Office365AvailableDomains set Sorting=3 where DomainName='aruba365.it'


GO

