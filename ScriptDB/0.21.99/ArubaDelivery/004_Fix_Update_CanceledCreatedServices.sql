USE ArubaDelivery
GO

SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED

UPDATE Services
SET ServiceStatusID = 10 --Deleted
WHERE ServiceID IN
(
	SELECT so.ServiceID
	FROM Office365Services s
	INNER JOIN Services so ON so.ServiceID = s.ServiceID
	WHERE ServiceStatusID = 7 --Created
	AND so.ProvisioningTypeID = 3 --Office365
	AND so.OrderID IN
	(
		select distinct i.IdOrdine
		from [SQLDBARUBA1].technorail.dbo.Items i
		inner join [SQLDBARUBA1].technorail.dbo.Ordini o on o.IdOrdine = i.IdOrdine
		where NomeTabCollegamento = 'ArubaDelivery.Office365Services'
		and o.Annullato = 1
		and i.IdPagamento is null
	)
)