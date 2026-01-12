/*
update iniziali
*/


-- CREATES THE PLATFORM CUSTOMERCODE COUNTER
if((select count(*) from [SYST_Numerators] where NumeratorCode='CUSTOMERS' and Companyid is null and BrandId is null)=0)
begin
	insert into [SYST_Numerators] (CompanyID,BrandID,NumeratorCode,IsEnabled) values (null,null,'CUSTOMERS',1)


	INSERT INTO [dbo].[SYST_NumeratorComponents]([NumeratorID],[Code],[Description],[Sql],[Text],[SequenceNumber],[AbsoluteSequenceNumber],[ResetSequenceBy],[LastDateUsed],[PaddingString],[SortIndex])
	VALUES((select NumeratorID from SYST_Numerators where NumeratorCODE='CUSTOMERS' and CompanyID is null and brandid is null),'PREFIX','Prefix  Customer',null,'SC-',null,null,null,null,null,1)

	INSERT INTO [dbo].[SYST_NumeratorComponents]([NumeratorID],[Code],[Description],[Sql],[Text],[SequenceNumber],[AbsoluteSequenceNumber],[ResetSequenceBy],[LastDateUsed],[PaddingString],[SortIndex])
	VALUES((select NumeratorID from SYST_Numerators where NumeratorCODE='CUSTOMERS'  and CompanyID is null and brandid is null),'COUNTER','Customer number counter padded to 10 zeroes',null,null,0,0,null,null,'0000000000',2)
end


DECLARE db_cursor CURSOR LOCAL FOR  
SELECT subjectid,subjectcode from  CUST_Subjects where subjecttypeid=2 --company
 
declare @CID int
declare @CCODE varchar(64)

OPEN db_cursor   
FETCH NEXT FROM db_cursor INTO @CID   ,@CCODE

WHILE @@FETCH_STATUS = 0   
BEGIN   
      
			if((select count(*) from [SYST_Numerators] where NumeratorCode='ORDERS' and Companyid =@CID)=0)
			begin
				insert into [SYST_Numerators] (CompanyID,BrandID,NumeratorCode,IsEnabled) values (@CID,null,'ORDERS',1)

				INSERT INTO [dbo].[SYST_NumeratorComponents]([NumeratorID],[Code],[Description],[Sql],[Text],[SequenceNumber],[AbsoluteSequenceNumber],[ResetSequenceBy],[LastDateUsed],[PaddingString],[SortIndex])
				VALUES((select NumeratorID from SYST_Numerators where NumeratorCODE='ORDERS' and CompanyID=@CID),'PREFIX','Prefix  Order',null,'01/',null,null,null,null,null,1)

				INSERT INTO [dbo].[SYST_NumeratorComponents]([NumeratorID],[Code],[Description],[Sql],[Text],[SequenceNumber],[AbsoluteSequenceNumber],[ResetSequenceBy],[LastDateUsed],[PaddingString],[SortIndex])
				VALUES((select NumeratorID from SYST_Numerators where NumeratorCODE='ORDERS' and CompanyID=@CID),'YEAR','Present Year padded to 4 digits','year(getdate())',null,null,null,null,null,'0000',2)

				INSERT INTO [dbo].[SYST_NumeratorComponents]([NumeratorID],[Code],[Description],[Sql],[Text],[SequenceNumber],[AbsoluteSequenceNumber],[ResetSequenceBy],[LastDateUsed],[PaddingString],[SortIndex])
				VALUES((select NumeratorID from SYST_Numerators where NumeratorCODE='ORDERS' and CompanyID=@CID),'SLASH','Slash separator',null,'/',null,null,null,null,null,3)

				INSERT INTO [dbo].[SYST_NumeratorComponents]([NumeratorID],[Code],[Description],[Sql],[Text],[SequenceNumber],[AbsoluteSequenceNumber],[ResetSequenceBy],[LastDateUsed],[PaddingString],[SortIndex])
				VALUES((select NumeratorID from SYST_Numerators where NumeratorCODE='ORDERS' and CompanyID=@CID),'COUNTER','Orders number counter, reset by year, padded to 5 0',null,null,0,0,'YEAR',null,'00000',4)
			end


			if((select count(*) from [SYST_Numerators] where NumeratorCode='USERNAMES' and Companyid =@CID)=0)
			begin
				insert into [SYST_Numerators] (CompanyID,BrandID,NumeratorCode,IsEnabled) values (@CID,null,'USERNAMES',1)


				INSERT INTO [dbo].[SYST_NumeratorComponents]([NumeratorID],[Code],[Description],[Sql],[Text],[SequenceNumber],[AbsoluteSequenceNumber],[ResetSequenceBy],[LastDateUsed],[PaddingString],[SortIndex])
				VALUES((select NumeratorID from SYST_Numerators where NumeratorCODE='USERNAMES' and CompanyID=@CID),'PREFIX','Prefix  usernames',null,@CCODE,null,null,null,null,null,1)

				INSERT INTO [dbo].[SYST_NumeratorComponents]([NumeratorID],[Code],[Description],[Sql],[Text],[SequenceNumber],[AbsoluteSequenceNumber],[ResetSequenceBy],[LastDateUsed],[PaddingString],[SortIndex])
				VALUES((select NumeratorID from SYST_Numerators where NumeratorCODE='USERNAMES' and CompanyID=@CID),'COUNTER','Username number counter padded to 5 0',null,null,0,0,null,null,'00000',2)
			end



			if((select count(*) from [SYST_Numerators] where NumeratorCode='CONTRACTS' and Companyid =@CID)=0)
			begin
				insert into [SYST_Numerators] (CompanyID,BrandID,NumeratorCode,IsEnabled) values (@CID,null,'CONTRACTS',1)


				INSERT INTO [dbo].[SYST_NumeratorComponents]([NumeratorID],[Code],[Description],[Sql],[Text],[SequenceNumber],[AbsoluteSequenceNumber],[ResetSequenceBy],[LastDateUsed],[PaddingString],[SortIndex])
				VALUES((select NumeratorID from SYST_Numerators where NumeratorCODE='CONTRACTS' and CompanyID=@CID),'PREFIX','Prefix  Contract',null,'C',null,null,null,null,null,1)

				INSERT INTO [dbo].[SYST_NumeratorComponents]([NumeratorID],[Code],[Description],[Sql],[Text],[SequenceNumber],[AbsoluteSequenceNumber],[ResetSequenceBy],[LastDateUsed],[PaddingString],[SortIndex])
				VALUES((select NumeratorID from SYST_Numerators where NumeratorCODE='CONTRACTS' and CompanyID=@CID),'COUNTER','Contract number counter padded to 5 0',null,null,0,0,null,null,'00000',2)
			end


       FETCH NEXT FROM db_cursor INTO @CID   ,@CCODE
END   

CLOSE db_cursor   
DEALLOCATE db_cursor

-- update counters with values inside tables