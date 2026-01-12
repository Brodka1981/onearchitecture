SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetAvailablePaymentTypes')
    DROP PROCEDURE dbo.[GetAvailablePaymentTypes]
GO

CREATE procedure [dbo].[GetAvailablePaymentTypes]
	@CompanyID int,
	@ProductFamilyID int,
	@ProductID int = null
as
Begin

	if((@ProductID is not null) and  (@ProductID > 0)) 
		BEGIN
			select [CompanyID],[ProductFamilyID],[ProductID],[PaymentTypeID],[Description],
			       [IsEnabled],[RedirectUrl],[RelativeIndex]
			  from [dbo].[COMM_AvailablePaymentTypes]
			 where CompanyID = @CompanyID
			   and ProductFamilyID = @ProductFamilyID
			   and ProductID = @ProductID
			   and IsEnabled = 1
		END
	else
		BEGIN
			select [CompanyID],[ProductFamilyID],[ProductID],[PaymentTypeID],[Description],
			       [IsEnabled],[RedirectUrl],[RelativeIndex]
			  from [dbo].[COMM_AvailablePaymentTypes]
			 where CompanyID = @CompanyID
			   and ProductFamilyID = @ProductFamilyID
			   and IsEnabled = 1
		END
end




GO
COMMIT
GO
