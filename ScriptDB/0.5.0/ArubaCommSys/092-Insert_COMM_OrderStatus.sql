
--Inserted
if not exists (select * from COMM_OrderStatus where StatusID = 1)
begin

INSERT INTO [dbo].COMM_OrderStatus(StatusID , Description)
VALUES (1, 'Inserted')

end

--ToBeProcesses
if not exists (select * from COMM_OrderStatus where StatusID = 2)
begin

INSERT INTO [dbo].COMM_OrderStatus(StatusID , Description)
VALUES (2, 'ToBeProcessed')

end


--Processing
if not exists (select * from COMM_OrderStatus where StatusID = 3)
begin

INSERT INTO [dbo].COMM_OrderStatus(StatusID , Description)
VALUES (3, 'Processing')

end

--Processed
if not exists (select * from COMM_OrderStatus where StatusID = 4)
begin

INSERT INTO [dbo].COMM_OrderStatus(StatusID , Description)
VALUES (4, 'Processed')

end

--Cancelled
if not exists (select * from COMM_OrderStatus where StatusID = 4)
begin

INSERT INTO [dbo].COMM_OrderStatus(StatusID , Description)
VALUES (4, 'Cancelled')

end