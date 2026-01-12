USE ArubaDelivery

BEGIN TRANSACTION

UPDATE PassiveInvoiceReconciliationExecutions
	SET ExitCode = 0, ExitDescription = 'Esecuzione terminata con successo', ExecutionStatusId = 5
	WHERE 1=1
		AND EndDate IS NOT NULL -- Executed at least once
		AND ExitCode IS NOT NULL -- With an exit code
		AND ExitCode NOT IN (0, 999) -- Exclude succeeded and in error (exception)

COMMIT TRANSACTION
