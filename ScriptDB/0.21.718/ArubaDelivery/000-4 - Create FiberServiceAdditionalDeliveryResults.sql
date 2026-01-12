USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceAdditionalDeliveryResults')
BEGIN

	CREATE TABLE FiberServiceAdditionalDeliveryResults(
		FiberServiceAdditionalDeliveryResultId INT IDENTITY(1,1) NOT NULL,
		FiberServiceAdditionalDeliveryStatusId INT NOT NULL,
		ResultReasonCode VARCHAR(3) NULL,
		ResultReasonMessage NVARCHAR(255) NULL,
	CONSTRAINT [PK_FiberServiceAdditionalDeliveryResults] PRIMARY KEY CLUSTERED (FiberServiceAdditionalDeliveryResultId ASC)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]	

	ALTER TABLE FiberServiceAdditionalDeliveryResults WITH CHECK ADD CONSTRAINT FK_FiberServiceAdditionalDeliveryResults_FiberServiceAdditionalDeliveryStatuses FOREIGN KEY(FiberServiceAdditionalDeliveryStatusId)
	REFERENCES FiberServiceAdditionalDeliveryStatuses(FiberServiceAdditionalDeliveryStatusId)

	ALTER TABLE FiberServiceAdditionalDeliveryResults CHECK CONSTRAINT FK_FiberServiceAdditionalDeliveryResults_FiberServiceAdditionalDeliveryStatuses

END