BEGIN TRANSACTION

USE [ArubaConfig]

/*
************* FK OperationAuthorizations *************
*/
--IF NOT EXISTS (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
--    WHERE CONSTRAINT_NAME = 'FK_OperationAuthorizations_Operations')
--BEGIN
--	ALTER TABLE [dbo].[OperationAuthorizations]  WITH CHECK ADD  CONSTRAINT [FK_OperationAuthorizations_Operations] FOREIGN KEY([OperationID])
--	REFERENCES [dbo].[Operations] ([OperationID])


--	ALTER TABLE [dbo].[OperationAuthorizations] CHECK CONSTRAINT [FK_OperationAuthorizations_Operations]
--END 
--GO

--IF NOT EXISTS (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
--    WHERE CONSTRAINT_NAME = 'FK_OperationAuthorizations_Roles')
--BEGIN
--	ALTER TABLE [dbo].[OperationAuthorizations]  WITH CHECK ADD  CONSTRAINT [FK_OperationAuthorizations_Roles] FOREIGN KEY([RoleID])
--	REFERENCES [dbo].[Roles] ([RoleID])


--	ALTER TABLE [dbo].[OperationAuthorizations] CHECK CONSTRAINT [FK_OperationAuthorizations_Roles]
--END 
--GO


COMMIT

GO