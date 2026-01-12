USE [ArubaRegistry]

BEGIN TRAN

UPDATE [Users]
	SET UserDefined = 1
WHERE UserId IN (
	SELECT u.UserId FROM [Users] u
	INNER JOIN [Intranet_Administration].[dbo].[Intranet_Utenti] ut ON u.Username = ut.NomeUtente + '@aruba.it'
)

COMMIT TRAN
