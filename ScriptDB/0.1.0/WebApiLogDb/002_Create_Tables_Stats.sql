USE `webapilogdb`;

create table if not exists reqstats (
	ctrl varchar(255) not null,
	act varchar(255) not null,
	res varchar(50) not null,
	reqnum int not null,
	minextime decimal(8,3) not null,
	avgextime decimal(8,3) not null,
	maxextime decimal(8,3) not null,
	reqnum20 int not null default 0,
	extime20 decimal(8,3) not null default 0,
	reqnum40 int not null default 0,
	extime40 decimal(8,3) not null default 0,
	reqnum60 int not null default 0,
	extime60 decimal(8,3) not null default 0,
	reqnum80 int not null default 0,
	extime80 decimal(8,3) not null default 0,
	reqnum100 int not null default 0,
	primary key(ctrl, act, res)
)
