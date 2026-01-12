USE [ArubaMessageBroker]
GO

UPDATE ConfigQueue
SET ConsumerInstances = 50
WHERE QueueName = 'aruba.queue.deliveryasync'
GO