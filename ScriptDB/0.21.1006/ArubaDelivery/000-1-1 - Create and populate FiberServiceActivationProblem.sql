USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceActivationProblem')
BEGIN

	CREATE TABLE FiberServiceActivationProblem(
		FiberServiceActivationProblemId INT NOT NULL,
		[Name] NVARCHAR(50) NOT NULL,
		IsActive BIT DEFAULT 1
	CONSTRAINT [PK_FiberServiceActivationProblem] PRIMARY KEY CLUSTERED (FiberServiceActivationProblemId ASC))

END

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'A&B FUORI SLA')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (1, 'A&B FUORI SLA')

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'ATTESA PERMESSO')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (2, 'ATTESA PERMESSO')

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'C&D FUORI SLA')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (3, 'C&D FUORI SLA')

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'CIVICO NON PRESENTE SU DB ARUBA')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (4, 'CIVICO NON PRESENTE SU DB ARUBA')

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'CIVICO NON PRESENTE SU DB OF')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (5, 'CIVICO NON PRESENTE SU DB OF')

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'CONFIGURAZIONE ERRATA VLAN')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (6, 'CONFIGURAZIONE ERRATA VLAN')

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'CONFIGURAZIONE ROUTER LIBERO')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (7, 'CONFIGURAZIONE ROUTER LIBERO')

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'CPE GUASTA')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (8, 'CPE GUASTA')

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'DAC ERRATA')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (9, 'DAC ERRATA')

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'DISDETTA PER CAMBIO DOMICILIO')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (10, 'DISDETTA PER CAMBIO DOMICILIO')

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'DOPPIA LINEA')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (11, 'DOPPIA LINEA')

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'ERRATA CONFIGURAZIONE CPE ARUBA')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (12, 'ERRATA CONFIGURAZIONE CPE ARUBA')

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'ERRORE CIVICO SU DB OF')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (13, 'ERRORE CIVICO SU DB OF')

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'ERRORE CONFIGURAZIONE CVLAN2 OF')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (14, 'ERRORE CONFIGURAZIONE CVLAN2 OF')

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'ERRORE INSTALLAZIONE FISICA')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (15, 'ERRORE INSTALLAZIONE FISICA')

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'ERRORE INVIO SVLAN DA ARUBA')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (16, 'ERRORE INVIO SVLAN DA ARUBA')

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'ERRORE ORDINE CLIENTE')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (17, 'ERRORE ORDINE CLIENTE')

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'ERRORE SVLAN SU DB OF')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (18, 'ERRORE SVLAN SU DB OF')

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'FALSO ESPLETATO')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (19, 'FALSO ESPLETATO')

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'LAMENTELA SERVIZIO OF')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (20, 'LAMENTELA SERVIZIO OF')

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'LUNGA ATTESA DAC')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (21, 'LUNGA ATTESA DAC')

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'MANCANZA PERMESSI')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (22, 'MANCANZA PERMESSI')

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'MANCATA CONFIGURAZIONE CPE ARUBA')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (23, 'MANCATA CONFIGURAZIONE CPE ARUBA')

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'MANCATA CONSEGNA ROUTER GIORNO ATTIVAZIONE')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (24, 'MANCATA CONSEGNA ROUTER GIORNO ATTIVAZIONE')

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'MANCATO APPUNTAMENTO')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (25, 'MANCATO APPUNTAMENTO')

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'MANCATO TEST NAVIGAZIONE')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (26, 'MANCATO TEST NAVIGAZIONE')

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'NESSUNA')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (27, 'NESSUNA')

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'PROBLEMA SU ACS ARUBA (DHCP)')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (28, 'PROBLEMA SU ACS ARUBA (DHCP)')
	
IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'RECESSO DOPO CONFERMA DAC')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (29, 'RECESSO DOPO CONFERMA DAC')
		
IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'REMOTE ID NON INVIATO DA OF')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (30, 'REMOTE ID NON INVIATO DA OF')
		
IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'RETROCESSIONE TECNICA BUILDING')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (31, 'RETROCESSIONE TECNICA BUILDING')
			
IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'RIFIUTO CLIENTE')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (32, 'RIFIUTO CLIENTE')
			
IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'RIMODULAZIONE GIORNO DAC CLIENTE')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (33, 'RIMODULAZIONE GIORNO DAC CLIENTE')
			
IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'SOSPENSIONE GIORNO DAC')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (34, 'SOSPENSIONE GIORNO DAC')
			
IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationProblem WHERE [Name] = 'TEST')
	INSERT INTO FiberServiceActivationProblem (FiberServiceActivationProblemId, [Name])
	VALUES (35, 'TEST')
