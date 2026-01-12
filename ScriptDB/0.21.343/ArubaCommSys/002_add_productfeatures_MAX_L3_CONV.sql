USE [ArubaCommSys]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
 
declare @ProductCode varchar(50) = 'SPID_IDENTITY_INDIVIDUAL'
declare @FeatureCode varchar(50) = 'CNSCNG25_MAX_L3_OF_SAME_TYPE'
declare @FeatureName varchar(50) = 'numero massimo di associazioni L3 dello stesso tipo'
declare @FeatureValue varchar(50) = '1'
declare @UnitOfMeasurementAbbreviation varchar(50) = 'UNT'
 
 
declare @ProductId int
select @ProductId = ProductID from COMM_Products where ProductCode = @ProductCode
 
declare @UnitOfMeasurementId int
select @UnitOfMeasurementId = UnitOfMeasurementID from COMM_UnitsOfMeasurement where Abbreviation = @UnitOfMeasurementAbbreviation
 
declare @FeatureId int
select @FeatureId = ProductFeatureID from COMM_ProductFeatures where ProductFeatureCode = @FeatureCode and ProductId = @ProductId
 
 
 
if @FeatureId is null
begin
    INSERT INTO [dbo].[COMM_ProductFeatures]
           ([ProductID]
          ,[ProductVariantID]
          ,[ProductFeatureCode]
          ,[Name]
          ,[Value]
          ,[UnitOfMeasurementID])
     VALUES
           (@ProductId
           ,null
           ,@FeatureCode
           ,@FeatureName
           ,@FeatureValue
           ,@UnitOfMeasurementId)
end
else
begin
     
    UPDATE [dbo].[COMM_ProductFeatures]
       SET ProductID = @ProductID,
           ProductVariantID = null,
           ProductFeatureCode = @FeatureCode,
           Name = @FeatureName,
           Value = @FeatureValue,
           UnitOfMeasurementID = @UnitOfMeasurementID
     where ProductFeatureID=@FeatureId         
end