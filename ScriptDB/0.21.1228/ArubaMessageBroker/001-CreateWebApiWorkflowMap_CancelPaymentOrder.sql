SET XACT_ABORT ON
BEGIN TRANSACTION
go

USE ArubaMessageBroker
go

IF EXISTS (SELECT 1
           FROM   MapperWebApiWorkflow
           WHERE  Controller = 'Payment'
                  AND Action = 'CancelPaymentOrder')
  BEGIN
      DELETE FROM MapperWebApiWorkflow
      WHERE  Controller = 'Payment'
             AND Action = 'CancelPaymentOrder'
  END

EXEC USP_AddOrUpdate_MapperWebApiWorkflow
  'Payment',
  'CancelPaymentOrderSDD',
  NULL,
  'Aruba.Workflow.ArubaWF',
  'Aruba.Workflow.ArubaWF.WFPayment.WFCancelPaymentOrderSdd'

COMMIT
go 