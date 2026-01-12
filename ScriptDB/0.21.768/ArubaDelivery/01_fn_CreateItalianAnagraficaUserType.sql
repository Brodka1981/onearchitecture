USE [ArubaDelivery]
GO

/****** Object:  UserDefinedFunction [dbo].[fn_CalculateItalianAnagraficaUserType]    Script Date: 03/12/2020 14:58:10 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (
    SELECT * FROM sysobjects WHERE id = object_id(N'fn_CalculateItalianAnagraficaUserType') 
    AND xtype IN (N'FN')
)
    DROP FUNCTION fn_CalculateItalianAnagraficaUserType
GO

-- =============================================
-- Author:		E-Security
-- Create date: 2020-12-02
-- Description:	Return Calculated UserTypeId for Italian Customers
-- =============================================
CREATE FUNCTION [dbo].[fn_CalculateItalianAnagraficaUserType](@fiscalCode varchar(25),@vatNumber varchar(25),@name varchar(50))
RETURNS int
AS
BEGIN
	
	DECLARE @tipoUtente int;

	--Persona fisica.
IF (IsNull(@vatNumber, '')='' AND  IsNull(@fiscalCode, '')!='' AND LEN(@fiscalCode)= 16 AND IsNull(@name, '')!='')
begin
set @tipoUtente = 1;
end

	--Ditta individuale.
if (IsNull(@vatNumber, '')!='' AND IsNull(@fiscalCode, '')!='' AND LEN(@fiscalCode)= 16 AND IsNull(@name, '')='')
begin
set @tipoUtente =  4;
end

	--Libero professionista.
if (IsNull(@vatNumber, '')!='' AND IsNull(@fiscalCode, '')!='' AND LEN(@fiscalCode)= 16 AND  IsNull(@name, '')!='')
begin
set @tipoUtente = 2;
end

	--Azienda.
if (IsNull(@vatNumber, '')!='' AND (IsNull(@fiscalCode, '')='' OR LEN(@fiscalCode)= 11) AND IsNull(@name, '')='')
begin
set @tipoUtente = 3;
end

RETURN @tipoUtente

END
GO

