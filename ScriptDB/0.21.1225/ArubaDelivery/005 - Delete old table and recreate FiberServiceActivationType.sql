USE [ArubaDelivery]
GO

IF EXISTS (
  SELECT * 
  FROM   sys.columns 
  WHERE  object_id = OBJECT_ID(N'[dbo].[FiberServiceActivationProblem]') 
         AND (name = 'Name' OR name = 'IsActive')
)
BEGIN
    
--drop table
DROP TABLE [dbo].[FiberServiceActivationProblem];

--create table
SET ANSI_NULLS ON


SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[FiberServiceActivationProblem](
	[FiberServiceActivationProblemId] [int] IDENTITY NOT NULL,
	[FiberServiceId] [int] NOT NULL,
	[FiberServiceActivationProblemTypeId] [int] NOT NULL,
 CONSTRAINT [PK_FiberServiceActivationProblem] PRIMARY KEY CLUSTERED 
(
	[FiberServiceActivationProblemId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]


ALTER TABLE [dbo].[FiberServiceActivationProblem]  WITH CHECK ADD  CONSTRAINT [FK_FiberServiceActivationProblem_FiberServiceActivationProblemTypes] FOREIGN KEY([FiberServiceActivationProblemTypeId])
REFERENCES [dbo].[FiberServiceActivationProblemTypes] ([FiberServiceActivationProblemTypeId])

ALTER TABLE [dbo].[FiberServiceActivationProblem] CHECK CONSTRAINT [FK_FiberServiceActivationProblem_FiberServiceActivationProblemTypes]

END