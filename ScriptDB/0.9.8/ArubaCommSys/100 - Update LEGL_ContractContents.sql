USE [ArubaCommSys]

update [LEGL_ContractContents] 
set [Text] = 'Cliccando su Conferma dichiaro di aver preso visione dell''  <a href="{0}" target="_blank">Informativa relativa al trattamento dei dati</a> resa da Aruba S.p.A. ai sensi dell''Art. 13 D.lgs. 196/2003, di rilasciare il consenso al trattamento dei dati personali per le finalità ivi indicate e di essere consapevole che, in mancanza di rilascio del consenso a tale trattamento, potranno trovare applicazione le disposizioni indicate nella predetta Informativa.'
where [Text] = N'Cliccando su Conferma dichiaro di aver preso visione dell''''
<a href="{0}" target="_blank">Informativa relativa al trattamento dei dati</a> resa da Aruba S.p.A. ai sensi dell''''Art. 13 D.lgs. 196/2003, di rilasciare il consenso al trattamento dei dati personali per le finalità ivi indicate e di essere consapevole che, in mancanza di rilascio del consenso a tale trattamento, potranno trovare applicazione le disposizioni indicate nella predetta Informativa.'

update [LEGL_ContractContents] SET DownloadUrl='https://hosting.aruba.it/informativa_arubaspa.pdf'
where  [DownloadUrl]='/content/docs/aruba_it_privacypolicy.pdf' and [Text] = 'Letta l''<a href="{0}" target="_blank">Informativa relativa al trattamento dei dati</a> rilascio il consenso per ricevere comunicazioni pubblicitarie e promozionali sui servizi Aruba.it, usufruire di sconti, omaggi ed offerte esclusive.'

update [LEGL_ContractContents] SET DownloadUrl='https://hosting.aruba.it/informativa_arubaspa.pdf'
where  [DownloadUrl]='/content/docs/aruba_it_privacypolicy.pdf' and [Text] = 'Cliccando su Conferma dichiaro di aver preso visione dell''  <a href="{0}" target="_blank">Informativa relativa al trattamento dei dati</a> resa da Aruba S.p.A. ai sensi dell''Art. 13 D.lgs. 196/2003, di rilasciare il consenso al trattamento dei dati personali per le finalità ivi indicate e di essere consapevole che, in mancanza di rilascio del consenso a tale trattamento, potranno trovare applicazione le disposizioni indicate nella predetta Informativa.'
