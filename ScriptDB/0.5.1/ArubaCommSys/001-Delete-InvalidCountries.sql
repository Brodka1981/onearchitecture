
use ArubaCommSys

delete
	from CUST_Countries
	where NameEnglish in ('Germania Rep. Democratica', 'cecoslovacchia', 'Antartide', 'Cina Repubblica Nazionale', 'Isole Minori Degli Stati Uniti')
	and	CountryID in (319, 331, 278, 332, 295)
