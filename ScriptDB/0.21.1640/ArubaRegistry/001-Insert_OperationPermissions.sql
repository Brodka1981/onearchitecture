USE [ArubaRegistry]
GO

SET XACT_ABORT ON
BEGIN TRANSACTION
GO

DECLARE 
@FullControl			INT = 1,
@Common					INT = 2,
@WriteAuthentication	INT = 3,
@ReadGeneric			INT = 4,
@ReadContract			INT = 5,
@WriteContract			INT = 6,
@ReadCustomer			INT = 7,
@WriteCustomer			INT = 8,
@InsertCustomer			INT = 9,
@CustomerHints			INT = 10,
@ReadNotification		INT = 11,
@WriteNotification		INT = 12,
@Payment				INT = 13,
@ReadProduct			INT = 14,
@WriteProduct			INT = 15,
@WriteOrder				INT = 16,
@ReadOrder				INT = 17,
@ReadServiceContract	INT = 18,
@ReadDedicatedServer	INT = 19,
@Pec					INT = 20,
@OperatorPermission 	INT = 21,
@ReadTermsConditions	INT = 22,
@WriteTermsConditions	INT = 23,
@DnsPermission			INT = 24,
@Perm_CommContracts_Invoicing 	INT = 30,
@Perm_CommContracts_Operator 	INT = 31,
@Perm_CommContracts_CallCenter 	INT = 32,
@CustAreaPecAdminPermission 	INT = 36,
@ESecurityAdminPermission 		INT = 37,
@CatalogFull					INT = 60



DECLARE  
@ServiceName varchar(10) = 'Spid',
@OperationName varchar(100) = 'GetSpidStatusByOrderId'



BEGIN TRY

	EXEC [dbo].[AddOperation] @ServiceName, @OperationName, @FullControl, @ReadCustomer, @WriteCustomer
	PRINT 'Create ' + @OperationName + ' operation and added permission'

		
	COMMIT TRANSACTION
END TRY
    BEGIN CATCH  
	  
		PRINT 'Error on Create Operation: ' + @OperationName
		PRINT 'Error Message: ' + ERROR_MESSAGE()
		
        ROLLBACK TRANSACTION

    END CATCH
GO
