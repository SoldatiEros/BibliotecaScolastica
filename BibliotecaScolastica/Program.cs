namespace BibliotecaScolastica
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //commento
            
            List<string> elencoLibri = new List<string>();
            List<string> caratteristicheLibri = new List<string>();

            Console.WriteLine("Questo programma consente la creazione dei libri e di una biblioteca che da la possibilità di testare le funzionalità dell'oggetto Libro e Biblioteca");
            Console.WriteLine("Clicca invio per iniziare...");
            Console.ReadKey();
            
            Console.WriteLine("Inserisci il nome dell'autore");
            string autore= Console.ReadLine();

            Console.WriteLine("Inserisci il titolo del libro");
            string titolo = Console.ReadLine();

            Console.WriteLine("Inserisci l'anno di pubblicazione del libro");
            string annoPubblicazione = Console.ReadLine();

            Console.WriteLine("Inserisci l'editore del libro");
            string editore = Console.ReadLine();

            Console.WriteLine("Inserisci il numero delle pagine del libro");
            string numeroPagine = Console.ReadLine();
        }
    }
}
