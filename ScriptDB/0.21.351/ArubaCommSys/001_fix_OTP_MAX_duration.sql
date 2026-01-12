USE [ArubaCommSys] 
GO 

SET ANSI_NULLS ON 
GO
SET QUOTED_IDENTIFIER ON
GO

/* Query che aggiorna a 2 anni la durata massima per gli OTP fisici 
   per il listino di primo acquisto della convenzione CNSCNG25
 */

BEGIN TRAN
DECLARE @SPID_OTP_DISPLAY_ID int
DECLARE @SPID_OTP_USB_ID int
DECLARE @SPID_CNSCNG25_PRICELIST int

/* GETTING PRODUCTS IDS */
SELECT @SPID_OTP_DISPLAY_ID = ProductID FROM COMM_Products WHERE ProductCode = 'SPID_OTP_DISPLAY'
SELECT @SPID_OTP_USB_ID = ProductID FROM COMM_Products WHERE ProductCode = 'SPID_OTP_USB'

/* GETTING PRICELIST */
SELECT @SPID_CNSCNG25_PRICELIST = PriceListID FROM COMM_PriceLists WHERE PriceListCode = 'SPID-CNSCNG25'

if @SPID_OTP_DISPLAY_ID is not null
   AND @SPID_OTP_USB_ID is not NULL
   and  @SPID_CNSCNG25_PRICELIST is not NULL
BEGIN

    UPDATE COMM_PriceListElements
    set MaxDurationPeriods = 2
    WHERE ProductID iN (@SPID_OTP_DISPLAY_ID, @SPID_OTP_USB_ID) 
        AND PriceListID = @SPID_CNSCNG25_PRICELIST 
        AND PricingTypeID = 2

END
GO

COMMIT
GO
