USE [ArubaNotification]

BEGIN TRAN

IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[fnSplitter]') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT'))
DROP FUNCTION [dbo].[fnSplitter]
GO

CREATE Function [dbo].[fnSplitter] (
	@IDs Varchar(max),
	@Separator Varchar(20) )  
Returns @Tbl_IDs Table  (ID varchar(255))  As  

Begin 
 -- Append comma
 Set @IDs =  @IDs + @Separator
 -- Indexes to keep the position of searching
 Declare @Pos1 Int
 Declare @pos2 Int
 
 -- Start from first character 
 Set @Pos1=1
 Set @Pos2=1

 While @Pos1<Len(@IDs)
 Begin
  Set @Pos1 = CharIndex(@Separator,@IDs,@Pos1)
  Insert @Tbl_IDs Select  Cast(Substring(@IDs,@Pos2,@Pos1-@Pos2) As varchar)
  -- Go to next non comma character
  Set @Pos2=@Pos1+1
  -- Search from the next charcater
  Set @Pos1 = @Pos1+1
 End 
 Return
End
GO

COMMIT TRAN
