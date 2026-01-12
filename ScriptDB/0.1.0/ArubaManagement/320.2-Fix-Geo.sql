SET XACT_ABORT ON
BEGIN TRAN

update dbo.CUST_Countries set NameEnglish = dbo.TMPProperCase(NameEnglish)
update dbo.CUST_Cities set NameEnglish = dbo.TMPProperCase(NameEnglish)

drop function TMPProperCase

COMMIT