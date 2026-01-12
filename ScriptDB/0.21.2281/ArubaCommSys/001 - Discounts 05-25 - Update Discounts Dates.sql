USE ArubaCommSys
GO

DECLARE @ArticoliTab TABLE (
serverCode nvarchar(50)
);

INSERT INTO @ArticoliTab(serverCode) VALUES('SETUPFEE_AVA105_22D')
INSERT INTO @ArticoliTab(serverCode) VALUES('SETUPFEE_AVA1061_22D')
INSERT INTO @ArticoliTab(serverCode) VALUES('SETUPFEE_AVA1071_22D')
INSERT INTO @ArticoliTab(serverCode) VALUES('SETUPFEE_AIA108_22D')
INSERT INTO @ArticoliTab(serverCode) VALUES('SETUPFEE_AIA109_22D')
INSERT INTO @ArticoliTab(serverCode) VALUES('SETUPFEE_AIA110_22D')
INSERT INTO @ArticoliTab(serverCode) VALUES('SETUPFEE_PRA10316C_22D')
INSERT INTO @ArticoliTab(serverCode) VALUES('SETUPFEE_PRA1034_22D')
INSERT INTO @ArticoliTab(serverCode) VALUES('SETUPFEE_PRA104_22D')
INSERT INTO @ArticoliTab(serverCode) VALUES('SETUPFEE_PRA105_22D')

update COMM_Discounts set ValidityBeginUtc = CAST('2025-08-01' AS datetime)
from COMM_Discounts D 
inner join @ArticoliTab ARTT ON ARTT.serverCode = D.DiscountCode

GO