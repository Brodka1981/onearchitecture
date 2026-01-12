use ArubaDelivery
go

update 
sslcertificateservices
set certificate_policy = '0686007F'
where SWITCHOFFSET(CONVERT(datetimeoffset, GeneratingOnUtc),'+02:00') 
	between  CONVERT(datetimeoffset, '2020-07-30 12:00 +02:00') 
	and CONVERT(datetimeoffset, '2020-08-03 16:00 +02:00')

 
