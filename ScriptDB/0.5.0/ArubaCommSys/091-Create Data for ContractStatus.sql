SET XACT_ABORT ON
BEGIN TRAN

GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

/*
************* CUST_CustomerIdentityTypes *************
*/
IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ContractStatus] WHERE [StatusID] = 1)
BEGIN
	INSERT INTO [dbo].[COMM_ContractStatus] ([StatusID],[Description]) VALUES (1,'Activating')
END																			  
GO																			  
IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ContractStatus] WHERE [StatusID] = 2)  
BEGIN																		  
	INSERT INTO [dbo].[COMM_ContractStatus] ([StatusID],[Description]) VALUES (2,'Active')
END																			  
GO																			  
IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ContractStatus] WHERE [StatusID] = 3)  
BEGIN																		  
	INSERT INTO [dbo].[COMM_ContractStatus] ([StatusID],[Description]) VALUES (3,'Suspending')
END																			  
GO																			  
IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ContractStatus] WHERE [StatusID] = 4)  
BEGIN																		  
	INSERT INTO [dbo].[COMM_ContractStatus] ([StatusID],[Description]) VALUES (4,'Suspended')
END																			  
GO																			  
IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ContractStatus] WHERE [StatusID] = 5)  
BEGIN																		  
	INSERT INTO [dbo].[COMM_ContractStatus] ([StatusID],[Description]) VALUES (5,'Reactivating')
END																			  
GO																			  
IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ContractStatus] WHERE [StatusID] = 8)  
BEGIN																		  
	INSERT INTO [dbo].[COMM_ContractStatus] ([StatusID],[Description]) VALUES (8,'Cancelling')
END																			  
GO																			  
IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ContractStatus] WHERE [StatusID] = 9)  
BEGIN																		  
	INSERT INTO [dbo].[COMM_ContractStatus] ([StatusID],[Description]) VALUES (9,'Cancelled')
END
GO
COMMIT
GO