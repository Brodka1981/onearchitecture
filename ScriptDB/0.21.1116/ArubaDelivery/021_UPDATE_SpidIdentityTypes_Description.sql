USE [ArubaDelivery]
GO

--1	SPID_IDENTITY_INDIVIDUAL	SPID Identity Individual person
--2	SPID_IDENTITY_LEGAL	SPID Identity Legal person
--3	SPID_IDENTITY_PROFESSIONAL	SPID Identity Professional

UPDATE SpidIdentityTypes SET Description = 'Aruba Id Personale' where Id = 1;
UPDATE SpidIdentityTypes SET Description = 'Aruba Id Aziendale' where Id = 2;
UPDATE SpidIdentityTypes SET Description = 'Aruba Id Professionale' where Id = 3;

GO