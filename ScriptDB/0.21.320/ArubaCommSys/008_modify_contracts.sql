USE [ArubaCommSys] 
GO 

SET ANSI_NULLS ON 
GO
SET QUOTED_IDENTIFIER ON
GO

BEGIN TRAN

--Recupero del contratto da modificare 
DECLARE @ContractContent_id int
SELECT @ContractContent_id = content.ContractContentID
	  from LEGL_Contracts contract
	       inner join LEGL_OperationContracts operation on operation.ContractID=contract.ContractID
	       inner join LEGL_ContractContents content on content.ContractID=contract.ContractID
	       inner join CUST_Subjects company on company.SubjectId=contract.CompanyID
	       inner join (select ContractID,max(Version) version
			     from LEGL_ContractContents
			    group by ContractID) maxVersion 
			   on content.ContractID=maxVersion.ContractID 
			  and content.Version=maxVersion.version
	 where company.SubjectCode='Aruba'
	   and (operation.ServiceName + '.' + operation.OperationName = 'Customer-Esec.Post')
       and (contract.ContractCode = 'ESEC_PRV-INFO')
       and content.Text like '%finalit?%'


if @ContractContent_id is not NULL
BEGIN

    UPDATE     LEGL_ContractContents
    SET Text = 'Dichiaro di aver preso visione dell''<a href="{0}" target="_blank">Informativa relativa al trattamento dei dati</a> resa da Aruba PEC S.p.a. e da Aruba S.p.a. ai sensi dell''Art. 13 D.lgs. 196/2003, di rilasciare il consenso al trattamento dei dati personali per le finalità ivi indicate e di essere consapevole che, in mancanza di rilascio del consenso a tale trattamento, potranno trovare applicazione le disposizioni indicate nella predetta Informativa.'
    WHERE    ContractContentID = @ContractContent_id

END
GO

COMMIT
GO
