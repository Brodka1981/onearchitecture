USE [ArubaDelivery]

IF NOT EXISTS (SELECT
			*
		FROM sys.objects
		WHERE object_id = OBJECT_ID(N'[dbo].[ServiceUserReferentHistory]')
		AND type IN (N'U'))
BEGIN
	CREATE TABLE dbo.ServiceUserReferentHistory (
		ID INT NOT NULL IDENTITY (1,1)
	   ,FiberServiceID INT NULL
	   ,FirstName NVARCHAR(150) NULL
	   ,LastName NVARCHAR(150) NULL
	   ,PhoneNumber VARCHAR(50) NULL
	   ,PhoneNumberCountryCode VARCHAR(4) NULL
	   ,[Login] VARCHAR(50) NULL
	   ,IPAddress VARCHAR(50) NULL
	   ,UpdateDate DATETIME NULL
	) ON [PRIMARY]

	ALTER TABLE dbo.ServiceUserReferentHistory ADD CONSTRAINT
	DFServiceUserReferentHistory_UpdateDate DEFAULT GETDATE() FOR UpdateDate

	ALTER TABLE dbo.ServiceUserReferentHistory ADD CONSTRAINT
	PKServiceUserReferentHistory PRIMARY KEY CLUSTERED
	(
	ID
	) WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]


	ALTER TABLE dbo.ServiceUserReferentHistory ADD CONSTRAINT
	FKServiceUserReferentHistory_FiberServices FOREIGN KEY
	(
	FiberServiceID
	) REFERENCES dbo.FiberServices
	(
	ServiceId
	) ON UPDATE NO ACTION
	ON DELETE NO ACTION


	ALTER TABLE dbo.ServiceUserReferentHistory SET (LOCK_ESCALATION = TABLE)

END
