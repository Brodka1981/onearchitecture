SET XACT_ABORT ON
BEGIN TRAN

GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

update dbo.CUST_Countries set NameEnglish = dbo.TMPProperCase(NameEnglish)
update dbo.CUST_Cities set NameEnglish = dbo.TMPProperCase(NameEnglish)

drop function TMPProperCase

COMMIT