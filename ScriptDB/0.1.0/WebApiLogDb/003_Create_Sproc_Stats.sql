USE `webapilogdb`;

drop procedure if exists usp_refresh_stats
;

delimiter $$

create procedure usp_refresh_stats (in hourDelta int)
begin

declare c_delta double;
declare c_delta_s20 double;
declare c_delta_s40 double;
declare c_delta_s60 double;
declare c_delta_s80 double;
declare  c_s20 int;
declare  c_s40 int;
declare  c_s60 int;
declare  c_s80 int;
declare c_s100 int;
declare c_ctrl varchar(255);
declare c_act varchar(255);
declare c_res varchar(255);
declare c_minextime double;
declare c_maxextime double;
declare c_curDone int default false;
declare c_curStats cursor for select ctrl as c_ctrl, act as c_act, res as c_res, minextime as c_minextime, maxextime as c_maxextime from reqstats;
declare continue handler for not found set c_curDone = true;

# 0. cleanup, temp tables

drop temporary table if exists reqtemp
;
drop temporary table if exists overreq
;

delete from reqstats
;

create temporary table reqtemp (
	ctrl varchar(255) not null,
	act varchar(255) not null,
	reqid varchar(255) not null,
	extime double not null,
	res varchar(50) not null,
	primary key(ctrl, act, reqid)
)
;

create temporary table overreq (
	reqid varchar(255) not null,
	primary key(reqid)
)
;

# 1. select per-request data into temp table reqstats

insert into reqtemp
select Request_Controller as ctrl, Request_Action as act, Request_RequestID as reqid,
	unix_timestamp(Response_Date) - unix_timestamp(Request_Date) as extime, LogLevel as res
from webapilogdb.webapilog
	where 1 = 1
	and Request_Controller is not null and Request_Controller != ''
	and Request_Action is not null and Request_Action != ''
	and Request_RequestID is not null and Request_RequestID != ''
	and Request_Date >= adddate(now(), interval -hourDelta hour)
	and LogType = 'RESPONSE'
group by Request_Controller, Request_Action, Request_RequestID
order by Request_Date desc
;

# 2. select aggregated stats into temp table reqstats

insert into reqstats (ctrl, act, res, reqnum, minextime, avgextime, maxextime)
select ctrl, act, res, count(*) as reqnum, Min(extime) as minextime, Avg(extime) avgextime, Max(extime) as maxextime
from reqtemp
group by ctrl, act, res
order by avgextime desc
;

# 3. find requests that fall into each 20% category

open c_curStats;

read_loop: loop
fetch c_curStats into c_ctrl, c_act, c_res, c_minextime, c_maxextime;
if c_curDone then
  leave read_loop;
end if;

#select concat(concat(concat(concat(c_ctrl, ' '), c_act), ' '), c_res);

set c_delta = (c_maxextime - c_minextime) / 5;
set c_delta_s20 = c_minextime + c_delta;
set c_delta_s40 = c_minextime + c_delta * 2;
set c_delta_s60 = c_minextime + c_delta * 3;
set c_delta_s80 = c_minextime + c_delta * 4;

select count(*) into  c_s20 from reqtemp where ctrl = c_ctrl and act = c_act and res = c_res
	and extime <= c_minextime + c_delta;
select count(*) into  c_s40 from reqtemp where ctrl = c_ctrl and act = c_act and res = c_res
	and extime > c_minextime + c_delta and extime <= c_minextime + c_delta * 2;
select count(*) into  c_s60 from reqtemp where ctrl = c_ctrl and act = c_act and res = c_res
	and extime > c_minextime + c_delta * 2 and extime <= c_minextime + c_delta * 3;
select count(*) into  c_s80 from reqtemp where ctrl = c_ctrl and act = c_act and res = c_res
	and extime > c_minextime + c_delta * 3 and extime <= c_minextime + c_delta * 4;
select count(*) into c_s100 from reqtemp where ctrl = c_ctrl and act = c_act and res = c_res
	and extime > c_minextime + c_delta * 4;

update reqstats set
	reqnum20 = c_s20, reqnum40 = c_s40, reqnum60 = c_s60, reqnum80 = c_s80, reqnum100 = c_s100,
	extime20 = c_minextime + c_delta, extime40 = c_minextime + c_delta * 2, extime60 = c_minextime + c_delta * 3, extime80 = c_minextime + c_delta * 4
	where ctrl = c_ctrl and act = c_act and res = c_res;

end loop;

close c_curStats;

# 3. delete requests with extime > 4 * avgextime (magic number 4, found empirically)

#insert into overreq
#select t.reqid from reqstats s join reqtemp t
#	on s.ctrl = t.ctrl and s.act = t.act and s.res = t.res
#where t.extime > 4 * s.avgextime
#;

#delete from reqtemp where reqid in (
#	select reqid from overreq
#)
#;

#delete from reqstats
#;

# 4. re-select aggregated stats into temp table reqstats

#insert into reqstats (ctrl, act, res, reqnum, minextime, avgextime, maxextime)
#select ctrl, act, res, count(*) as reqnum, Min(extime) as minextime, Avg(extime) avgextime, Max(extime) as maxextime
#from reqtemp
#group by ctrl, act, res
#order by avgextime desc
#;

drop temporary table if exists reqtemp
;
drop temporary table if exists overreq
;

# OLD script

#select Request_Controller, Request_Action, Result, Max(ExecTime) as MaxTime,
#	count(*) as ReqCount, Avg(ExecTime) AvgTime from
#(
#	SELECT Request_Controller, Request_Action, Request_RequestID,
#		Max(logdate)-Min(logdate) as ExecTime, Min(loglevel) as Result
#	FROM webapilogdb.webapilog where 1 = 1
#	group by Request_Controller, Request_Action, Request_RequestID
#	order by Request_Date desc
#) as i
#group by Request_Controller, Request_Action, Result
#order by AvgTime desc

end $$
delimiter ;
