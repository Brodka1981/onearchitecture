USE [ArubaDelivery]
GO

/****** Object:  Table [dbo].[FiberServiceActivationProblem]    Script Date: 15/07/2022 09:53:38 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (
  SELECT * 
  FROM   sys.columns 
  WHERE  object_id = OBJECT_ID(N'[dbo].[FiberServiceActivationProblemTypes]') 
)
BEGIN

--create table
CREATE TABLE [dbo].[FiberServiceActivationProblemTypes](
	[FiberServiceActivationProblemTypeId] [int] NOT NULL,
	[Name] [nvarchar](50) NOT NULL
 CONSTRAINT [PK_FiberServiceActivationProblemType] PRIMARY KEY CLUSTERED 
(
	[FiberServiceActivationProblemTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

--insert data
INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (1, 'A&B FUORI SLA')

INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (2, 'ATTESA PERMESSO')

INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (3, 'C&D FUORI SLA')
		  
INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (4, 'CIVICO NON PRESENTE SU DB ARUBA')

INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (5, 'CIVICO NON PRESENTE SU DB OF')

INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (6, 'CONFIGURAZIONE ERRATA VLAN')

INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (7, 'CONFIGURAZIONE ROUTER LIBERO')

INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (8, 'CPE GUASTA')

INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (9, 'DAC ERRATA')

INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (10, 'DISDETTA PER CAMBIO DOMICILIO')
		  
INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (11, 'DOPPIA LINEA')

INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (12, 'ERRATA CONFIGURAZIONE CPE ARUBA')

INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (13, 'ERRORE CIVICO SU DB OF')

INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (14, 'ERRORE CONFIGURAZIONE CVLAN2 OF')

INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (15, 'ERRORE INSTALLAZIONE FISICA')

INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (16, 'ERRORE INVIO SVLAN DA ARUBA')

INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (17, 'ERRORE ORDINE CLIENTE')

INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (18, 'ERRORE SVLAN SU DB OF')

INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (19, 'FALSO ESPLETATO')
		  
INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (20, 'LAMENTELA SERVIZIO OF')

INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (21, 'LUNGA ATTESA DAC')

INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (22, 'MANCANZA PERMESSI')

INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (23, 'MANCATA CONFIGURAZIONE CPE ARUBA')

INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (24, 'MANCATA CONSEGNA ROUTER GIORNO ATTIVAZIONE')

INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (25, 'MANCATO APPUNTAMENTO')

INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (26, 'MANCATO TEST NAVIGAZIONE')
		  
INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (27, 'NESSUNA')

INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (28, 'PROBLEMA SU ACS ARUBA (DHCP)')

INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (29, 'RECESSO DOPO CONFERMA DAC')

INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (30, 'REMOTE ID NON INVIATO DA OF')

INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (31, 'RETROCESSIONE TECNICA BUILDING')

INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (32, 'RIFIUTO CLIENTE')

INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (33, 'RIMODULAZIONE GIORNO DAC CLIENTE')

INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (34, 'SOSPENSIONE GIORNO DAC')

INSERT INTO [dbo].[FiberServiceActivationProblemTypes]
           ([FiberServiceActivationProblemTypeId] ,[Name])
     VALUES
           (35, 'TEST')

END