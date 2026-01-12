USE [ArubaDelivery]
GO

/****** Object:  Table [dbo].[FiberServiceRouterTypes]    Script Date: 13/10/2020 11.03.57 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * 
                 FROM INFORMATION_SCHEMA.TABLES 
                 WHERE TABLE_SCHEMA = 'dbo' 
                 AND  TABLE_NAME = 'FiberServiceSupportTypes')
BEGIN

	CREATE TABLE [dbo].[FiberServiceSupportTypes](
		[FiberServiceSupportTypeId] [int] IDENTITY(1,1) NOT NULL,
		[Code] [nvarchar](50) NOT NULL,
		[Description] [nvarchar](150) NOT NULL,
            [OFServiceName] [varchar](50) NULL,
	 CONSTRAINT [PK_FiberServiceSupportTypes] PRIMARY KEY CLUSTERED 
	(
		[FiberServiceSupportTypeId] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]

END
GO

if not exists(select 1 from FiberServiceSupportTypes where Code='FIBER_SUPPORT_BASE')
begin


	INSERT INTO [dbo].[FiberServiceSupportTypes]
           ([Code]
           ,[Description]
           ,[OFServiceName])
     VALUES
           ('FIBER_SUPPORT_BASE'
           ,'Assistenza'
           ,NULL)
end

if not exists(select 1 from FiberServiceSupportTypes where Code='FIBER_SUPPORT_PLUS')
begin


	INSERT INTO [dbo].[FiberServiceSupportTypes]
           ([Code]
           ,[Description]
           ,[OFServiceName])
     VALUES
           ('FIBER_SUPPORT_PLUS'
           ,'Assistenza Plus'
           ,4)
end