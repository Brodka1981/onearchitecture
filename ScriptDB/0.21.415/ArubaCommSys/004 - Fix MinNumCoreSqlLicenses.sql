use ArubaCommSys
GO
SET XACT_ABORT ON
BEGIN TRANSACTION

	DECLARE @productCodes table(RowID int not null primary key identity(1,1), ProductCode nvarchar(10) not null)
	DECLARE @RowsToProcess  int
	DECLARE @CurrentRow     int
	DECLARE @currentProductCode     nvarchar(10)
	DECLARE @currentProductId     int


	insert into @productCodes (ProductCode) values 
										('DBN1'),
										('DBN2'),
										('DBN3'),
										('DBQ1'),
										('DBQ2'),
										('DBQ3'),
										('DBS1'),
										('DBS2'),
										('DBS3')

	SET @RowsToProcess=14

	SET @CurrentRow=0
	WHILE @CurrentRow<@RowsToProcess
	BEGIN
		SET @CurrentRow=@CurrentRow+1
		SELECT @currentProductCode=ProductCode FROM @productCodes WHERE RowID=@CurrentRow

		SELECT @currentProductId=ProductID from COMM_Products WHERE ProductCode = @currentProductCode
		
		UPDATE COMM_PriceModifierRules 
		SET CustomModifier = 'Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers.MinCoreSqlServerModifier'
		WHERE ProductID = @currentProductId AND CustomModifier =  'Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers.CoreLicenseModifier'
		
	END
GO	
COMMIT
GO