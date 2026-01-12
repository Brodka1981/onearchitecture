

declare @TransactionName nvarchar(100) = 'IdentityID_DeliveryData' ;
declare @RetErrorMsg	nvarchar(1000) ; 

begin transaction @TransactionName
begin try

---------------- TRY -------------------
		IF NOT EXISTS (
		SELECT * 
		FROM   sys.columns 
		WHERE  object_id = OBJECT_ID(N'[dbo].[DeliveryData]') 
				AND [name] = 'IdentityID'
		)
		BEGIN
			PRINT 'Adding IdentityID on table DeliveryData.'
			ALTER TABLE DeliveryData ADD IdentityID varchar(12) NULL;
		END
---------------- END TRY -------------------
		
commit transaction @TransactionName ;
END TRY
BEGIN CATCH 
	ROLLBACK TRANSACTION @TransactionName
	SET @RetErrorMsg = ' > ' + ERROR_MESSAGE()
	print @RetErrorMsg
END CATCH 

GO
