USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.FiberServiceVoiceProfiles') AND type = N'U')
BEGIN
	CREATE TABLE dbo.FiberServiceVoiceProfiles
	(
		FiberServiceVoiceProfileId INT NOT NULL,

		MessageNetFlatId INT NOT NULL,
		MessageNetPriceListId INT NOT NULL,

		IsDefault BIT NOT NULL,

		CONSTRAINT PK_FiberServiceVoiceProfiles PRIMARY KEY (FiberServiceVoiceProfileId)
	) ON [PRIMARY];

	INSERT FiberServiceVoiceProfiles (FiberServiceVoiceProfileId, MessageNetFlatId, MessageNetPriceListId, IsDefault) VALUES
		(1, 2621, 61542, 1), -- National 3000min
		(2, 3263, 61542, 0); -- International 400min
END
GO
	