USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'FiberServiceAppointmentSurveys')
BEGIN

CREATE TABLE [dbo].[FiberServiceAppointmentSurveys](
	[SurveyId] [int] IDENTITY(1,1) NOT NULL,
	[FiberServiceId] [int] NOT NULL,
	[AppointmentDate] [datetime] NOT NULL,
	[SurveySentOnUtc] [datetime] NULL
 CONSTRAINT [PK_FiberServiceAppointmentSurveys] PRIMARY KEY CLUSTERED 
(
	[SurveyId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

CREATE UNIQUE NONCLUSTERED INDEX IX_FiberServiceId_AppointmentDate
   ON FiberServiceAppointmentSurveys (FiberServiceId, AppointmentDate);

END