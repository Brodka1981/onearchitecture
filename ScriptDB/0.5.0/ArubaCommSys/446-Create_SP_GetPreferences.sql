SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetPreferences')
    DROP PROCEDURE dbo.[GetPreferences]
GO


CREATE procedure [dbo].[GetPreferences]
	@CustomerCode varchar(64)
As
Begin

	select [Key],[Value]
	  from [CUST_Preferences] cp inner join
	  CUST_Subjects sub on sub.subjectid = cp.customerid
	 where 
	 sub.subjectcode = @CustomerCode

END





GO
COMMIT
GO
