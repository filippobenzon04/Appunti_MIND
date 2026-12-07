
Console.Write("     ___                            __  _                             \n" +
              "    /   |  ____  ____  __  ______  / /_(_)                            \n" +
              "   / /| | / __ \\/ __ \\/ / / / __ \\/ __/ /                          \n" +
              "  / ___ |/ /_/ / /_/ / /_/ / / / / /_/ /                              \n" +
              " /_/  |_/ .___/ .___/\\__._/_/ /_/\\__/_/   a cura di Benzon Filippo  \n" +
              "       /_/   /_/                                                      \n ");
Console.WriteLine();

/*
    ___                            __  _ 
   /   |  ____  ____  __  ______  / /_(_)
  / /| | / __ \/ __ \/ / / / __ \/ __/ /    
 / ___ |/ /_/ / /_/ / /_/ / / / / /_/ /     
/_/  |_/ .___/ .___/\__._/_/ /_/\__/_/   a cura di Benzon Filippo 
      /_/   /_/                          


/* ISTRUZIONI CONDIZIONALI  --->  if (), else if (), else ()
 * 
 * Servono a valutare delle condizioni basandosi sul valore booleano (true O false)
 * e si possono utilizare per dare al programma delle istruzini che interpreta in questo modo:
 * "Se succede questo, fai questo; altrimentri faria questo. Poi "else if" viene usato qualora
 * ci fossero più condizioni da valutare.
 */

Console.WriteLine("\nESEMPIO ---> ISTRUZIONI CONDIZIONALI");

Console.WriteLine("\n----- VALUTAZIONI UNIVERSITARIE -----");

int n;
int votoMassimo = 31;

if (!int.TryParse(Console.ReadLine(), out n) || n > votoMassimo)            // Questa condizione serve a dire che: Se l'utente NON scriverà (Not = !)  
{                                                                          // un numero intero oppure è maggiore di 31, darà come risultato                                                                           
    Console.WriteLine("Valore non valido");                                // "Valore non valido".
    return;
}

if (n == votoMassimo)
{
    Console.WriteLine("IL MASSIMO DEI VOTI CON LODE !!! - CONGRATULAZIONI :D");
}
else if (n == 30)
{
    Console.WriteLine("IL MASSIMO DEI VOTI - COMPLIMENTI :D");
}
else if (n >= 18)
{
    Console.WriteLine("SEI PROMOSSO :)");
}
else
{
    Console.WriteLine("SEI BOCCIATO :(");
}


/* CICLI DI ITERAZIONE  --->  while (), for (), do while () 
 * 
 * I cicli servo a ripetere delle istruzoni per quante volte vogliamo noi, e ciò viene determinato
 * con una condizione. Il "while" viene usato per iterare cose semplici, mentre il "for" viene
 * utilizzato in contesti più complessi. Solitamente viene sfruttato per costruire grigle o
 * per semplicemente iterare elementi utilizzando più dimensioni (concetto presente negli array)
 */

Console.WriteLine("\nESEMPIO ---> CICLI DI ITERAZIONE ");

Console.WriteLine("\n----- LISTA DELLA SPESA -----");

int text = 1;

while (text < 10)
{
    Console.Write($"{text++} ");
    Console.ReadLine();
}

Console.WriteLine("\n----- GRIGLIA NUMERATA -----");

int rows = 10;
int columns = 20;

for (int i = 0; i < rows + 1; i++)
{
    Console.WriteLine("\n");

    for (int j = 1; j < columns + 1; j++)
    {
        Console.Write($" {i * j,5}");
    }
}
Console.WriteLine();

/* Array ---> int[] valore = new int[3] 
 * 
 * 
 */


/* OBJECT ORIENTED PROGRAMMING (OOP) ---> Classi, Metodi, Proprietà
 * 
 * La Programmazione orientata ad oggetti consiste nel gesitire dei dati
 * del nostro codice con l'incapsulamento di essi, utilizzando Classi che ci 
 * aiutano a distinguere gli elementi del nostro programma, i Metodi che servono
 * a ad esegiiure delle operazioni quando vengono invocate usando i modificatori
 * di accesso (private, public, protected, internal) e le proprietà (get e set).
 */

Console.WriteLine("\nESEMPIO ---> OBJECT ORIENTED PROGRAMMING (OOP)");

Console.WriteLine("\n----- I METODI -----");

Presentazioni("Filippo",22);
Presentazioni("Marco",21);
Presentazioni("Giacomo",22);

void Presentazioni(string nome, int età)                // le variabili tra parentesi che sono comprese nel metodo sono nella cosidetta                                                 
{                                                       // "firma del metodo" e indica che quando verrà invocato il metodo, 
    Console.WriteLine($"Ciao, mi chiamo {nome}");       // dovrà restituire quegli esatti tipi di variabili nell'ordine giusto.
    Console.WriteLine($"Ho {età} anni\n");
}





