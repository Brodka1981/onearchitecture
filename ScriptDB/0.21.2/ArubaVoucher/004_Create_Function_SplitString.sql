IF EXISTS (SELECT * FROM sys.objects WHERE type = 'TF' AND name = 'fn_SplitString')
	DROP FUNCTION fn_SplitString;
GO

CREATE FUNCTION fn_SplitString (@stringToSplit VARCHAR(MAX), @delimiterChar CHAR(1))
RETURNS @returnList TABLE (Item NVARCHAR(500))
WITH EXECUTE AS CALLER
AS
BEGIN

	DECLARE @item NVARCHAR(255)
	DECLARE @pos INT

	WHILE CHARINDEX(@delimiterChar, @stringToSplit) > 0
		BEGIN
		SELECT @pos  = CHARINDEX(@delimiterChar, @stringToSplit)  
		SELECT @item = SUBSTRING(@stringToSplit, 1, @pos-1)

		INSERT INTO @returnList 
		SELECT @item

		SELECT @stringToSplit = SUBSTRING(@stringToSplit, @pos+1, LEN(@stringToSplit)-@pos)
	END

	INSERT INTO @returnList
	SELECT @stringToSplit

	RETURN

END