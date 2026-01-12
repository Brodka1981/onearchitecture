if exists (select 1 from sys.procedures where name = 'USP_Refresh_Stats')
	drop proc USP_Refresh_Stats
go

create proc USP_Refresh_Stats (@hourDelta as int = 12) as begin

	declare @c_delta as decimal(19,4)
	declare @c_delta_s20 as decimal(19,4)
	declare @c_delta_s40 as decimal(19,4)
	declare @c_delta_s60 as decimal(19,4)
	declare @c_delta_s80 as decimal(19,4)
	declare @c_s20 as int
	declare @c_s40 as int
	declare @c_s60 as int
	declare @c_s80 as int
	declare @c_s100 as int
	declare @c_ctrl as varchar(255)
	declare @c_act as varchar(255)
	declare @c_res as varchar(255)
	declare @c_minextime as decimal(19,4)
	declare @c_maxextime as decimal(19,4)

	declare c_curStats cursor local static for 
		select	ctrl as c_ctrl, 
			act as c_act, 
			res as c_res, 
			minextime as c_minextime, 
			maxextime as c_maxextime 
		from	reqstats

	delete from reqstats

	create table #reqtemp (
		ctrl varchar(255) not null,
		act varchar(255) not null,
		reqid varchar(255) not null,
		extime decimal(19,4) not null,
		res varchar(50) not null,
		primary key(ctrl, act, reqid)
	)

	create table #overreq (
		reqid varchar(255) not null,
		primary key(reqid)
	)

	-- 1. select per-request data into temp table reqstats

	insert into #reqtemp
		(ctrl,
		act,
		reqid,
		extime,
		res)
	select	Request_Controller as ctrl, 
		Request_Action as act, 
		Request_RequestID as reqid,
		cast(sum(datediff(millisecond, Request_Date, Response_Date)) as decimal(19,4)) / 1000 as extime, 
		max(LogLevel) as res
	from	webapilog
	where	1 = 1
	and	len(Request_Controller) > 0
	and	len(Request_Action) > 0
	and	len(Request_RequestID) > 0
	and	Request_Date >= dateadd(hour, @hourDelta * -1, getdate())
	and	LogType = 'RESPONSE'
	group by Request_Controller,
		Request_Action,
		Request_RequestID
	order by max(Request_Date) desc


	-- 2. select aggregated stats into temp table reqstats

	insert into reqstats 
		(ctrl, 
		act, 
		res, 
		reqnum, 
		minextime, 
		avgextime, 
		maxextime)
	select	ctrl, 
		act, 
		res, 
		count(*) as reqnum, 
		min(extime) as minextime, 
		avg(extime) avgextime, 
		max(extime) as maxextime
	from	#reqtemp
	group by ctrl, act, res
	order by avgextime desc

	-- 3. find requests that fall into each 20% category

	open c_curStats
	fetch next from c_curStats into @c_ctrl, @c_act, @c_res, @c_minextime, @c_maxextime
	while @@fetch_status = 0 begin

		set @c_delta = (@c_maxextime - @c_minextime) / 5;
		set @c_delta_s20 = @c_minextime + @c_delta;
		set @c_delta_s40 = @c_minextime + @c_delta * 2;
		set @c_delta_s60 = @c_minextime + @c_delta * 3;
		set @c_delta_s80 = @c_minextime + @c_delta * 4;

		select	@c_s20 = count(*)
		from	#reqtemp
		where	ctrl = @c_ctrl
		and	act = @c_act
		and	res = @c_res
		and	extime <= @c_minextime + @c_delta
		
		select	@c_s40 = count(*)
		from	#reqtemp
		where	ctrl = @c_ctrl 
		and	act = @c_act 
		and	res = @c_res
		and	extime > @c_minextime + @c_delta 
		and	extime <= @c_minextime + @c_delta * 2
		
		select	@c_s60 = count(*)
		from	#reqtemp
		where	ctrl = @c_ctrl 
		and	act = @c_act 
		and	res = @c_res
		and	extime > @c_minextime + @c_delta * 2 
		and	extime <= @c_minextime + @c_delta * 3
		
		select	@c_s80 = count(*)
		from	#reqtemp
		where	ctrl = @c_ctrl
		and	act = @c_act
		and	res = @c_res
		and	extime > @c_minextime + @c_delta * 3
		and	extime <= @c_minextime + @c_delta * 4
		
		select	@c_s100 = count(*)
		from	#reqtemp 
		where	ctrl = @c_ctrl 
		and	act = @c_act 
		and	res = @c_res
		and	extime > @c_minextime + @c_delta * 4

		update reqstats set
			reqnum20 = @c_s20,
			reqnum40 = @c_s40, 
			reqnum60 = @c_s60, 
			reqnum80 = @c_s80, 
			reqnum100 = @c_s100,
			extime20 = @c_minextime + @c_delta, 
			extime40 = @c_minextime + @c_delta * 2, 
			extime60 = @c_minextime + @c_delta * 3, 
			extime80 = @c_minextime + @c_delta * 4
		where	ctrl = @c_ctrl 
		and	act = @c_act 
		and	res = @c_res
		
		fetch next from c_curStats into @c_ctrl, @c_act, @c_res, @c_minextime, @c_maxextime
	end
	close c_curStats
	deallocate c_curStats


	drop table #reqtemp
	drop table #overreq

end

