BEGIN TRANSACTION

if not exists (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_LEGL_ContractSignatures_COMM_Articles')
begin
	
	ALTER TABLE [dbo].[LEGL_ContractSignatures]  WITH CHECK ADD  CONSTRAINT [FK_LEGL_ContractSignatures_COMM_Articles] FOREIGN KEY([ArticleID])
	REFERENCES [dbo].[COMM_Articles] ([ArticleID])

	ALTER TABLE [dbo].[LEGL_ContractSignatures] CHECK CONSTRAINT [FK_LEGL_ContractSignatures_COMM_Articles]

end 
GO
	
if not exists (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_LEGL_ProductContracts_COMM_Articles')
begin	
	
	ALTER TABLE [dbo].[LEGL_ProductContracts]  WITH CHECK ADD  CONSTRAINT [FK_LEGL_ProductContracts_COMM_Articles] FOREIGN KEY([ArticleID])
	REFERENCES [dbo].[COMM_Articles] ([ArticleID])

	ALTER TABLE [dbo].[LEGL_ProductContracts] CHECK CONSTRAINT [FK_LEGL_ProductContracts_COMM_Articles]

end

GO

COMMIT

GO