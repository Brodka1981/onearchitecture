USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES 
           WHERE TABLE_NAME = N'FiberAreas')
BEGIN
  
  CREATE TABLE FiberAreas(
	AreaId int,
	Code varchar(50),
	primary key (AreaId)
  )

END

if not exists (select 1 from FiberAreas where AreaId = 1)
begin
	insert into FiberAreas
		(AreaId,Code)
	values
		(1,'AB')
end

if not exists (select 1 from FiberAreas where AreaId = 2)
begin
	insert into FiberAreas
		(AreaId,Code)
	values
		(2,'CD')
end


IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES 
           WHERE TABLE_NAME = N'FiberBuildingStates')
BEGIN
  
  CREATE TABLE FiberBuildingStates(
	AreaId int,
	BuildingStateId int,
	Description varchar(255),
	NumDaysSLA int NULL,
	primary key (AreaId,BuildingStateId),
	FOREIGN KEY (AreaId) REFERENCES FiberAreas(AreaId)
  )

END

--INSERT DATAS
declare @BuildingStateId int
declare @Description varchar(255)
declare @NumDaysSLA int
declare @AreaId int

set @BuildingStateId = 102
set @Description = 'FTTH - La linea è vendibile, si garantisce l''attivazione in 10 gg'
set @NumDaysSLA = 10
set @AreaId = 1

if not exists (select 1 from FiberBuildingStates where AreaId = @AreaId and BuildingStateId = @BuildingStateId)
begin

	insert into FiberBuildingStates
		(AreaId,BuildingStateId,Description,NumDaysSLA)
	values
		(@AreaId,@BuildingStateId,@Description,@NumDaysSLA)

end
else
begin
	update FiberBuildingStates
	   set Description = @Description,
	       NumDaysSLA = @NumDaysSLA
	 where AreaId = @AreaId 
	   and BuildingStateId = @BuildingStateId
end

set @BuildingStateId = 103
set @Description = 'FTTH - La linea non è vendibile la verifica copertura da esito negativo'
set @NumDaysSLA = null
set @AreaId = 1

if not exists (select 1 from FiberBuildingStates where AreaId = @AreaId and BuildingStateId = @BuildingStateId)
begin

	insert into FiberBuildingStates
		(AreaId,BuildingStateId,Description,NumDaysSLA)
	values
		(@AreaId,@BuildingStateId,@Description,@NumDaysSLA)

end
else
begin
	update FiberBuildingStates
	   set Description = @Description,
	       NumDaysSLA = @NumDaysSLA
	 where AreaId = @AreaId 
	   and BuildingStateId = @BuildingStateId
end

set @BuildingStateId = 104
set @Description = 'FTTH - La linea è vendibile, si garantisce l''attivazione in 10 gg'
set @NumDaysSLA = 10
set @AreaId = 1

if not exists (select 1 from FiberBuildingStates where AreaId = @AreaId and BuildingStateId = @BuildingStateId)
begin

	insert into FiberBuildingStates
		(AreaId,BuildingStateId,Description,NumDaysSLA)
	values
		(@AreaId,@BuildingStateId,@Description,@NumDaysSLA)

end
else
begin
	update FiberBuildingStates
	   set Description = @Description,
	       NumDaysSLA = @NumDaysSLA
	 where AreaId = @AreaId 
	   and BuildingStateId = @BuildingStateId
end

set @BuildingStateId = 105
set @Description = 'FTTH - La linea è vendibile, si garantisce l''attivazione in 10 gg'
set @NumDaysSLA = 10
set @AreaId = 1

if not exists (select 1 from FiberBuildingStates where AreaId = @AreaId and BuildingStateId = @BuildingStateId)
begin

	insert into FiberBuildingStates
		(AreaId,BuildingStateId,Description,NumDaysSLA)
	values
		(@AreaId,@BuildingStateId,@Description,@NumDaysSLA)

end
else
begin
	update FiberBuildingStates
	   set Description = @Description,
	       NumDaysSLA = @NumDaysSLA
	 where AreaId = @AreaId 
	   and BuildingStateId = @BuildingStateId
end

set @BuildingStateId = 106
set @Description = 'FTTH - La linea non è vendibile la verifica copertura da esito negativo'
set @NumDaysSLA = null
set @AreaId = 1

if not exists (select 1 from FiberBuildingStates where AreaId = @AreaId and BuildingStateId = @BuildingStateId)
begin

	insert into FiberBuildingStates
		(AreaId,BuildingStateId,Description,NumDaysSLA)
	values
		(@AreaId,@BuildingStateId,@Description,@NumDaysSLA)

end
else
begin
	update FiberBuildingStates
	   set Description = @Description,
	       NumDaysSLA = @NumDaysSLA
	 where AreaId = @AreaId 
	   and BuildingStateId = @BuildingStateId
end

set @BuildingStateId = 107
set @Description = 'FTTH - La linea non è vendibile la verifica copertura da esito negativo'
set @NumDaysSLA = null
set @AreaId = 1

if not exists (select 1 from FiberBuildingStates where AreaId = @AreaId and BuildingStateId = @BuildingStateId)
begin

	insert into FiberBuildingStates
		(AreaId,BuildingStateId,Description,NumDaysSLA)
	values
		(@AreaId,@BuildingStateId,@Description,@NumDaysSLA)

end
else
begin
	update FiberBuildingStates
	   set Description = @Description,
	       NumDaysSLA = @NumDaysSLA
	 where AreaId = @AreaId 
	   and BuildingStateId = @BuildingStateId
end

set @BuildingStateId = 108
set @Description = 'FTTH - La linea non è vendibile la verifica copertura da esito negativo'
set @NumDaysSLA = null
set @AreaId = 1

if not exists (select 1 from FiberBuildingStates where AreaId = @AreaId and BuildingStateId = @BuildingStateId)
begin

	insert into FiberBuildingStates
		(AreaId,BuildingStateId,Description,NumDaysSLA)
	values
		(@AreaId,@BuildingStateId,@Description,@NumDaysSLA)

end
else
begin
	update FiberBuildingStates
	   set Description = @Description,
	       NumDaysSLA = @NumDaysSLA
	 where AreaId = @AreaId 
	   and BuildingStateId = @BuildingStateId
end

set @BuildingStateId = 109
set @Description = 'FTTH - La linea non è vendibile la verifica copertura da esito negativo'
set @NumDaysSLA = null
set @AreaId = 1

if not exists (select 1 from FiberBuildingStates where AreaId = @AreaId and BuildingStateId = @BuildingStateId)
begin

	insert into FiberBuildingStates
		(AreaId,BuildingStateId,Description,NumDaysSLA)
	values
		(@AreaId,@BuildingStateId,@Description,@NumDaysSLA)

end
else
begin
	update FiberBuildingStates
	   set Description = @Description,
	       NumDaysSLA = @NumDaysSLA
	 where AreaId = @AreaId 
	   and BuildingStateId = @BuildingStateId
end

set @BuildingStateId = 110
set @Description = 'FTTH - La linea è vendibile, si garantisce l''attivazione in 5 gg'
set @NumDaysSLA = 5
set @AreaId = 1

if not exists (select 1 from FiberBuildingStates where AreaId = @AreaId and BuildingStateId = @BuildingStateId)
begin

	insert into FiberBuildingStates
		(AreaId,BuildingStateId,Description,NumDaysSLA)
	values
		(@AreaId,@BuildingStateId,@Description,@NumDaysSLA)

end
else
begin
	update FiberBuildingStates
	   set Description = @Description,
	       NumDaysSLA = @NumDaysSLA
	 where AreaId = @AreaId 
	   and BuildingStateId = @BuildingStateId
end

set @BuildingStateId = 101
set @Description = 'FTTH - La linea non è vendibile'
set @NumDaysSLA = null
set @AreaId = 2

if not exists (select 1 from FiberBuildingStates where AreaId = @AreaId and BuildingStateId = @BuildingStateId)
begin

	insert into FiberBuildingStates
		(AreaId,BuildingStateId,Description,NumDaysSLA)
	values
		(@AreaId,@BuildingStateId,@Description,@NumDaysSLA)

end
else
begin
	update FiberBuildingStates
	   set Description = @Description,
	       NumDaysSLA = @NumDaysSLA
	 where AreaId = @AreaId 
	   and BuildingStateId = @BuildingStateId
end

set @BuildingStateId = 102
set @Description = 'FTTH - La linea è vendibile, si garantisce l''attivazione in 29 gg'
set @NumDaysSLA = 29
set @AreaId = 2

if not exists (select 1 from FiberBuildingStates where AreaId = @AreaId and BuildingStateId = @BuildingStateId)
begin

	insert into FiberBuildingStates
		(AreaId,BuildingStateId,Description,NumDaysSLA)
	values
		(@AreaId,@BuildingStateId,@Description,@NumDaysSLA)

end
else
begin
	update FiberBuildingStates
	   set Description = @Description,
	       NumDaysSLA = @NumDaysSLA
	 where AreaId = @AreaId 
	   and BuildingStateId = @BuildingStateId
end

set @BuildingStateId = 201
set @Description = 'FWA - La linea non è vendibile'
set @NumDaysSLA = null
set @AreaId = 2

if not exists (select 1 from FiberBuildingStates where AreaId = @AreaId and BuildingStateId = @BuildingStateId)
begin

	insert into FiberBuildingStates
		(AreaId,BuildingStateId,Description,NumDaysSLA)
	values
		(@AreaId,@BuildingStateId,@Description,@NumDaysSLA)

end
else
begin
	update FiberBuildingStates
	   set Description = @Description,
	       NumDaysSLA = @NumDaysSLA
	 where AreaId = @AreaId 
	   and BuildingStateId = @BuildingStateId
end

set @BuildingStateId = 202
set @Description = 'FWA - La linea non è vendibile'
set @NumDaysSLA = null
set @AreaId = 2

if not exists (select 1 from FiberBuildingStates where AreaId = @AreaId and BuildingStateId = @BuildingStateId)
begin

	insert into FiberBuildingStates
		(AreaId,BuildingStateId,Description,NumDaysSLA)
	values
		(@AreaId,@BuildingStateId,@Description,@NumDaysSLA)

end
else
begin
	update FiberBuildingStates
	   set Description = @Description,
	       NumDaysSLA = @NumDaysSLA
	 where AreaId = @AreaId 
	   and BuildingStateId = @BuildingStateId
end

set @BuildingStateId = 302
set @Description = 'PAC/PAL - La linea non è vendibile'
set @NumDaysSLA = null
set @AreaId = 2

if not exists (select 1 from FiberBuildingStates where AreaId = @AreaId and BuildingStateId = @BuildingStateId)
begin

	insert into FiberBuildingStates
		(AreaId,BuildingStateId,Description,NumDaysSLA)
	values
		(@AreaId,@BuildingStateId,@Description,@NumDaysSLA)

end
else
begin
	update FiberBuildingStates
	   set Description = @Description,
	       NumDaysSLA = @NumDaysSLA
	 where AreaId = @AreaId 
	   and BuildingStateId = @BuildingStateId
end
