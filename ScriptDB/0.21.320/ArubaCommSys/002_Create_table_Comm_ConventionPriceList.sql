SET XACT_ABORT ON

USE [ArubaCommSys]
GO

BEGIN TRAN

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[COMM_ConventionPriceList]') AND type = N'U')
BEGIN
    CREATE TABLE [dbo].[COMM_ConventionPriceList](
        ConventionPriceListID [int] IDENTITY(1,1) NOT NULL,
        [ConventionID] INT NOT NULL,
        [PriceListID] INT NOT NULL
        CONSTRAINT [PK_ConventionPriceList] PRIMARY KEY CLUSTERED ([ConventionPriceListID] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
				ON [PRIMARY],
		CONSTRAINT [UK_ConventionPL_Ass] UNIQUE NONCLUSTERED ([ConventionID] ASC, [PriceListID] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
			    ON [PRIMARY]
    ) ON [PRIMARY]

    ALTER TABLE [dbo].[COMM_ConventionPriceList] WITH CHECK ADD CONSTRAINT [FK_Convention] FOREIGN KEY ([ConventionID])
	REFERENCES [dbo].[COMM_Conventions] ([ConventionID])
    ALTER TABLE [dbo].[COMM_ConventionPriceList] WITH CHECK ADD CONSTRAINT [FK_PriceList] FOREIGN KEY ([PriceListID])
	REFERENCES [dbo].[COMM_PriceLists] ([PriceListID])
END
GO

COMMIT
GO
