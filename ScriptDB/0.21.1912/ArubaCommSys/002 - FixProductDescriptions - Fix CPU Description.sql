Use ArubaCommSys
GO

Declare @Prodotto int 
select @Prodotto = ProductID from COMM_products where ProductCode = 'CP67_22D'

update COMM_Products set Name = 'Upgrade to AMD EPYC 7763 or 7713P (64c x 2.45 GHz)', DisplayName = 'Upgrade to AMD EPYC 7763 or 7713P (64c x 2.45 GHz)' where ProductID = @Prodotto
GO