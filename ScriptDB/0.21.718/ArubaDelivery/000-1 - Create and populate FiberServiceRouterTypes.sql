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
                 AND  TABLE_NAME = 'FiberServiceRouterTypes')
BEGIN

	CREATE TABLE [dbo].[FiberServiceRouterTypes](
		[FiberServiceRouterTypeId] [int] IDENTITY(1,1) NOT NULL,
		[Code] [nvarchar](50) NOT NULL,
		[Description] [nvarchar](150) NOT NULL,
		[OFDeviceType] [varchar](100) NULL,
	 CONSTRAINT [PK_FiberServiceRouterTypes] PRIMARY KEY CLUSTERED 
	(
		[FiberServiceRouterTypeId] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]

END
GO

if not exists(select 1 from FiberServiceRouterTypes where Code='FIBER_ROUTER_FRITZ_7530')
begin


	INSERT INTO [dbo].[FiberServiceRouterTypes]
           ([Code]
           ,[Description]
		   ,[OFDeviceType])
     VALUES
           ('FIBER_ROUTER_FRITZ_7530'
           ,'Router Fritz 7530'
		   ,'CPE_ARUBA')
end