USE [ArubaDelivery]
GO
/****** Object:  Table [dbo].[SpidIdentificationTypes]    Script Date: 18/07/2016 11:46:20 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

begin tran

IF NOT EXISTS(SELECT 1 FROM sys.Objects WHERE Object_id = OBJECT_ID(N'dbo.SpidL3Types') AND Type = N'U')
BEGIN

CREATE TABLE [dbo].[SpidL3Types]
(
      [Id] INT NOT NULL
    , [Code] NVARCHAR(50) COLLATE Latin1_General_CI_AS NOT NULL
    , [Description] NVARCHAR(150) COLLATE Latin1_General_CI_AS NOT NULL
    , CONSTRAINT [PK_SpidL3Types] PRIMARY KEY ([Id] ASC)
)

END

IF NOT EXISTS(SELECT 1 FROM sys.Objects WHERE Object_id = OBJECT_ID(N'dbo.SpidL3Services') AND Type = N'U')
BEGIN

CREATE TABLE [dbo].[SpidL3Services]
(
      [ServiceId] INT NOT NULL
    , [L3ServiceTypeId] INT NOT NULL
    , [Duration] INT NOT NULL
    , [Quantity] INT NOT NULL
    , CONSTRAINT [PK_SpidL3Services] PRIMARY KEY ([ServiceId] ASC, [L3ServiceTypeId] ASC)
)
 
ALTER TABLE [dbo].[SpidL3Services] WITH CHECK ADD CONSTRAINT [FK_SpidL3Services_SpidL3Types] FOREIGN KEY([L3ServiceTypeId]) REFERENCES [dbo].[SpidL3Types] ([Id])
ALTER TABLE [dbo].[SpidL3Services] CHECK CONSTRAINT [FK_SpidL3Services_SpidL3Types]

END
commit tran