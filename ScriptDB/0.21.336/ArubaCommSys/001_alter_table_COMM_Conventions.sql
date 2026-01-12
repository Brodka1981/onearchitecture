SET XACT_ABORT ON
BEGIN TRAN
 
SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO
 
USE [ArubaCommSys]
GO
 
IF NOT EXISTS (select * from sys.columns where  Name = N'ConventionTypeID' and Object_ID = Object_ID(N'COMM_Conventions'))
BEGIN
	ALTER TABLE [COMM_Conventions]
	ADD [ConventionTypeID] int NOT NULL DEFAULT 1;
END

COMMIT
GO 


