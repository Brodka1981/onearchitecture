Use [ArubaDelivery]
GO

IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[__TMP_UPD_LoginServices_]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[__TMP_UPD_LoginServices_]
GO

CREATE PROCEDURE [dbo].[__TMP_UPD_LoginServices_] @ServiceID int AS
BEGIN
    DECLARE @ParentServiceID int = 0;
    DECLARE @ParentLoginID int = 0;
    DECLARE @ParentLogin VARCHAR(50) = '';

    /*  Recupero il parent service ID   */
    SELECT @ParentServiceID = ParentServiceID FROM SERVICES WHERE SERVICEID = @ServiceID
    /*  Recupero i dati di login prendendoli dal parent  */
    SELECT @ParentLoginID = LoginID, @ParentLogin = [Login] FROM SERVICES WHERE SERVICEID = @ParentServiceID

    PRINT ('Updating services :' + CONVERT(VARCHAR(50), @ServiceID) + 'with values: ' + CONVERT(VARCHAR(50), @ParentLoginID) + ' - ' + @ParentLogin)
    IF (@ParentLoginID IS NOT NULL AND @ParentLoginID > 0) OR (@ParentLogin IS NOT NULL AND @ParentLogin <> '')
        /*  Aggiorno i dati sul servizio figlio  */
        UPDATE Services
        SET [Login] = @ParentLogin, LoginID = @ParentLoginID
        WHERE ServiceID = @ServiceID and [Login] is NULL AND CLASSOFSERVICEiD = 25
END
GO

Declare @SP_TXT as nvarchar(100);

BEGIN TRY
	BEGIN Tran
   
    Set @SP_TXT = '__TMP_UPD_LoginServices_  584627'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  584473'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  584023'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  583656'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  583204'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  583083'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  582666'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  582548'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  582399'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  582392'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  582227'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  582188'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  582181'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  582136'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  582011'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  581701'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  581591'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  580166'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  579715'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  579714'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  579713'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  579450'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  579166'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  578833'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  578193'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  577883'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  577648'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  577644'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  577388'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  577371'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  577158'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  577085'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  576950'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  576843'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  576828'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  576347'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  576296'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  576048'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  575442'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  575038'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  574894'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  574883'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  574637'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  574269'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  574128'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  573272'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  571822'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  571722'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  571517'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  571193'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  571005'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  570738'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  570630'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  569827'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  569724'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  569688'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  569033'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  568695'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  568544'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  568326'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  568034'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  567832'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  567295'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  567282'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  567131'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  567116'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  566723'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  566208'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  566198'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  566179'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  566178'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  566177'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  565015'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  564945'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  564098'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  564055'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  564033'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  564029'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  563578'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  563287'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  563283'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  563278'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  562465'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  562390'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  561944'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  561056'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  560894'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  560873'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  560804'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  560352'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  560077'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  559789'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  559463'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  559228'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  559155'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  559067'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  559010'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  557395'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  556842'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  556222'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  556184'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  556066'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  555764'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  555752'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  555486'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  555482'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  555481'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  555454'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  554295'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  553950'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  553821'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  553369'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  553162'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  553136'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  553095'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  552485'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  551351'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  550083'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  550054'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  549629'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  549299'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  548429'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  548182'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  548092'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  548047'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  547879'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  547478'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  545637'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  545147'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  545090'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  544621'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  544431'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  544424'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  544093'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  543397'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  543396'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  543219'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  542817'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  542678'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  542559'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  541865'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  541864'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  541454'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  541272'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  541126'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  540808'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  540718'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  539931'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  539662'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  539592'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  539575'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  539378'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  539008'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  538969'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  538914'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  538792'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  538770'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  538422'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  538346'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  538308'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  538279'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  538271'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  538231'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  538230'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  538229'; Exec sp_executesql @SP_TXT;
    Set @SP_TXT = '__TMP_UPD_LoginServices_  538214'; Exec sp_executesql @SP_TXT;    
		
	Commit Tran
END TRY
BEGIN CATCH
	PRINT ERROR_MESSAGE()
	ROLLBACK Tran
	
END CATCH; 
GO

IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[__TMP_UPD_LoginServices_]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[__TMP_UPD_LoginServices_]
GO