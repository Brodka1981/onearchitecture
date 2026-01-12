use ArubaCommSys

declare @ValidityBeginUtc datetime = '2024-03-21 00:00:00.000'

update [COMM_Discounts] set ValidityBeginUtc = @ValidityBeginUtc where discountCode ='SETUPFEE_AVI101_22D'
update [COMM_Discounts] set ValidityBeginUtc = @ValidityBeginUtc where discountCode ='SETUPFEE_AVI102_22D'
update [COMM_Discounts] set ValidityBeginUtc = @ValidityBeginUtc where discountCode ='SETUPFEE_AVI103_22D'
update [COMM_Discounts] set ValidityBeginUtc = @ValidityBeginUtc where discountCode ='SETUPFEE_AVI104_22D'
update [COMM_Discounts] set ValidityBeginUtc = @ValidityBeginUtc where discountCode ='SETUPFEE_AVA105_22D'
update [COMM_Discounts] set ValidityBeginUtc = @ValidityBeginUtc where discountCode ='SETUPFEE_AVA106_22D'
update [COMM_Discounts] set ValidityBeginUtc = @ValidityBeginUtc where discountCode ='SETUPFEE_AVA107_22D'
