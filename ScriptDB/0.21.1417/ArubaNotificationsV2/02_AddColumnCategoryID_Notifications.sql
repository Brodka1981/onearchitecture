

declare @TransactionName nvarchar(100) = 'CategoryID_Notifications' ;
declare @RetErrorMsg	nvarchar(1000) ; 

begin transaction @TransactionName
begin try

---------------- TRY -------------------
		IF NOT EXISTS (
		SELECT * 
		FROM   sys.columns 
		WHERE  object_id = OBJECT_ID(N'[dbo].[Notifications]') 
				AND [name] = 'CategoryID'
		)
		BEGIN
			PRINT 'Adding CategoryID on table Notifications.'
			ALTER TABLE Notifications ADD CategoryID INT  NOT NULL DEFAULT 9;
			ALTER TABLE [Notifications] ADD FOREIGN KEY (CategoryID) REFERENCES [Categories](CategoryID);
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
