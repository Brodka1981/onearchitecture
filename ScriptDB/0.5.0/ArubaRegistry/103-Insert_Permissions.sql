SET XACT_ABORT ON
	BEGIN TRANSACTION
	
		USE [ArubaRegistry]

		GO

		SET ANSI_NULLS ON
		SET QUOTED_IDENTIFIER ON
		SET ANSI_PADDING ON
		GO
		
		
--FullControl
		if not exists (select * from Permissions where [Description] = 'FullControl')
		begin
		--insert Permissions -> FullControl
		INSERT INTO [dbo].Permissions ([Description])  
		VALUES ('FullControl')		
		end
		
--Common
		if not exists (select * from Permissions where [Description] = 'Common')
		begin
		--insert Permissions -> Common
		INSERT INTO [dbo].Permissions ([Description]) 
		VALUES ('Common')		
		end
		
--WriteAuthentication
		if not exists (select * from Permissions where [Description] = 'WriteAuthentication')
		begin	
		--insert Permissions -> WriteAuthentication
		INSERT INTO [dbo].Permissions ([Description]) 
		VALUES ('WriteAuthentication')		
		end

--ReadGeneric
		if not exists (select * from Permissions where [Description] = 'ReadGeneric')
		begin	
		--insert Permissions -> ReadGeneric
		INSERT INTO [dbo].Permissions ([Description]) 
		VALUES ('ReadGeneric')		
		end
		
--ReadContract
		if not exists (select * from Permissions where [Description] = 'ReadContract')
		begin	
		--insert Permissions -> ReadContract
		INSERT INTO [dbo].Permissions ([Description]) 
		VALUES ('ReadContract')		
		end
		
--WriteContract
		if not exists (select * from Permissions where [Description] = 'WriteContract')
		begin
		--insert Permissions -> WriteContract
		INSERT INTO [dbo].Permissions ([Description])  
		VALUES ('WriteContract')		
		end
		
--ReadCustomer
		if not exists (select * from Permissions where [Description] = 'ReadCustomer')
		begin	
		--insert Permissions -> ReadCustomer
		INSERT INTO [dbo].Permissions ([Description]) 
		VALUES ('ReadCustomer')		
		end
		
--WriteCustomer		
		if not exists (select * from Permissions where [Description] = 'WriteCustomer')
		begin
		--insert Permissions -> WriteCustomer
		INSERT INTO [dbo].Permissions ([Description])  
		VALUES ('WriteCustomer')		
		end

--InsertCustomer
		if not exists (select * from Permissions where [Description] = 'InsertCustomer')
		begin
		--insert Permissions -> InsertCustomer
		INSERT INTO [dbo].Permissions ([Description])  
		VALUES ('InsertCustomer')		
		end

--CustomerHints
		if not exists (select * from Permissions where [Description] = 'CustomerHints')
		begin
		--insert Permissions -> CustomerHints
		INSERT INTO [dbo].Permissions ([Description])  
		VALUES ('CustomerHints')		
		end
		
--ReadNotification
		if not exists (select * from Permissions where [Description] = 'ReadNotification')
		begin
		--insert Permissions -> ReadNotification
		INSERT INTO [dbo].Permissions ([Description])  
		VALUES ('ReadNotification')		
		end
		
--WriteNotification
		if not exists (select * from Permissions where [Description] = 'WriteNotification')
		begin
		--insert Permissions -> WriteNotification
		INSERT INTO [dbo].Permissions ([Description])  
		VALUES ('WriteNotification')		
		end
		
--Payment
		if not exists (select * from Permissions where [Description] = 'Payment')
		begin	
		--insert Permissions -> Payment
		INSERT INTO [dbo].Permissions ([Description]) 
		VALUES ('Payment')		
		end
		

--ReadProduct
		if not exists (select * from Permissions where [Description] = 'ReadProduct')
		begin
		--insert Permissions -> ReadProduct
		INSERT INTO [dbo].Permissions ([Description]) 
		VALUES ('ReadProduct')		
		end
		
--WriteProduct		
		if not exists (select * from Permissions where [Description] = 'WriteProduct')
		begin
				--insert Permissions -> WriteProduct
		INSERT INTO [dbo].Permissions ([Description])  
		VALUES ('WriteProduct')		
		end

--WriteOrder
		if not exists (select * from Permissions where [Description] = 'WriteOrder')
		begin
				--insert Permissions -> WriteOrder
		INSERT INTO [dbo].Permissions ([Description])  
		VALUES ('WriteOrder')		
		end

--ReadOrder
		if not exists (select * from Permissions where [Description] = 'ReadOrder')
		begin
				--insert Permissions -> ReadOrder
		INSERT INTO [dbo].Permissions ([Description])  
		VALUES ('ReadOrder')		
		end
		
--ReadServiceContract
		if not exists (select * from Permissions where [Description] = 'ReadServiceContract')
		begin
				--insert Permissions -> ReadServiceContracts
		INSERT INTO [dbo].Permissions ([Description])  
		VALUES ('ReadServiceContract')		
		end

--ReadDedicatedServer,
		if not exists (select * from Permissions where [Description] = 'ReadDedicatedServer')
		begin
				--insert Permissions -> ReadDedicatedServer
		INSERT INTO [dbo].Permissions ([Description])  
		VALUES ('ReadDedicatedServer')		
		end
		
--Pec,
		if not exists (select * from Permissions where [Description] = 'Pec')
		begin
				--insert Permissions -> Pec
		INSERT INTO [dbo].Permissions ([Description])  
		VALUES ('Pec')		
		end		
		
--OperatorPermission,
		if not exists (select * from Permissions where [Description] = 'OperatorPermission')
		begin
				--insert Permissions -> OperatorPermission
		INSERT INTO [dbo].Permissions ([Description])  
		VALUES ('OperatorPermission')		
		end		
		
		
		
	
	
	COMMIT TRANSACTION