## FUNZIONAMENTO GENERALE ##

Il motore di parsing dei template funziona leggendo riga per riga l'intero contenuto.

Il funzionamento viene suddiviso in due fasi:
- Costruzione dell'albero
- Visita dei nodi

La prima fase, la costruzione dell'albero, prende in ingresso il contenuto del template e ne elabora
una vista ad albero. I vari parsers hanno il compito di trasformare le righe di testo semplice in nodi.
Per ogni riga vengono quindi invocati tutti i parser definiti nell'istanza fornita di ParsingContext.

Per evitare dei loop infiniti, in caso nessun parser sia in grado di gestire una determinata riga,
viene usato il seguente metodo:
	- viene salvata una copia della riga corrente.
	- la riga corrente viene fatta passare attraverso tutti i parsers.
	- se la riga corrente è uguale alla sua copia originale significa che nessun parser è stato in grado di gestirla.
A questo punto, se è stato definito un LastChanceParser viene invocato, e se la riga risulta ancora uguale alla copia 
originale viene sollevata un'eccezione.
Un LastChanceParser non è altro che un parser comune che viene però invocato solo in questo specifico caso.
(Vedi classe DefaultLastChanceParser)

Una volta creata la struttura ad albero sarà possibile navigarla e visitarla per eseguire qualsiasi operazione
sui nodi che la compongono.
Al momento sono stati implementati il rendering e la validazione dei nodi dell'albero.


###################
## ESEMPIO D'USO ##

In questo esempio viene riportato il codice utilizzato per renderizzare un template.

	var parsingContext = ParsingContext.New()
		.AddAllKnownParsers() // Aggiunge tutti i parser noti all'elenco dei parsers disponibili.
		.WithDefaultLastChanceParsers() // Imposta il last chance parser di default.
		.Build();

	var templateReader = new TemplateReader(parsingContext, Parameter.TemplatedContent);
            
	var root = templateReader.BuildTemplateTree(); // Crea l'albero dal template e mi ritorna il nodo radice.

	// Renderizzo il contenuto dell'albero come testo usando uno StringBuilder.

	var sb = new StringBuilder();

	var renderingContext = new RenderingContext(
		parameters,
		snippets,
		output: new StringBuilderRenderingOutput(sb)
	);

	var renderer = new RenderingVisitor(renderingContext);

	root.Accept(renderingContext, renderer);

	// Ora dentro lo StringBuilder ho tutto il template renderizzato.	


#####################################
## COME GESTIRE UN NUOVO COSTRUTTO ##

Mettiamo caso si voglia gestire un nuovo costrutto, per esempio "{XXX:PAR1}...{/XXX}".

1 - Come primo passo sarà necessario creare un nuovo tipo di nodo.
	Un nodo deve: 
		- derivare dalla classe base TreeNode.
		- memorizzare i dati utili, nel nostro esempio dovrò salvare il nome del parametro.
		- se necessario, specificare il comportamento di visita dello stesso (override metodo Accept).

	public sealed class XXXNode : TreeNode 
	{
		public string ParameterName {get;}
		
		public override void Accept(VisitingContext context, INodeVisitor visitor)
        {
            visitor.VisitXXX(this);
        }
	}

2 - Se necessario, aggiungere all'interfaccia INodeVisitor i metodi Visit necessari. 
	Nell'esempio è richiesta l'aggiunta del metodo VisitXXX.

3 - Occore quindi creare un nuovo parser, cioè una nuova classe che implementi l'interfaccia IParser.

	public sealed class XXXParser : IParser 
	{
		public void Parse(ParsingContext context, ref string textBlock)
		{
			...
		}
	}

	Lo scopo di questo metodo è di interpretare il testo presente in 'textBlock' e creare uno o più
	nodi di tipo XXXNode valorizzando in modo opportuno i suoi campi.
	I nodi creati andranno poi aggiunti all'albero di nodi che si sta costruendo:
	per es. context.NodesHierarchy.Peek().AddChild(xxxNode) aggiunge al nodo padre un nuovo nodo.

	Non esiste nessun obbligo su come parsare i dati, l'unica cosa che DEVE essere fatta è "consumare" il contenuto
	della stringa 'textBlock', rimuovere cioè dal suo contenuto il blocco di testo parsato.

4 - È possibile, ma non necessario, includere il nuovo parser nell'elenco all'interno del metodo AddAllKnownParsers
	nella classe ParsingContext.

5 - Creare dei test nel progetto UnitTestNotificationTemplateEngine. 
	Nel caso d'esempio andrebbe creato il file XXXTests.cs e al suo interno creare tutti i test case necessari.
	
		
	
	