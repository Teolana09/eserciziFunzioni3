namespace eserciziFunzioni3
{
    internal class Program
    {
        static string TitleCase (string input)
        {
            string[] nomi = input.Split(' ');
            for (int i = 0; i < nomi.Length; i++)
            {
                if (nomi[i].Length > 0)
                {
                    nomi[i] = char.ToUpper(nomi[i][0]) + nomi[i].Substring(1).ToLower();
                }
            }
            return string.Join(" ", nomi);
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Progetto 3 Funzioni 08/02/2026");
            Console.WriteLine("Inserisci un titolo :");
            string titolo = Console.ReadLine();
            string titoloFormattato = TitleCase(titolo);
            Console.WriteLine("Titolo formattato: " + titoloFormattato);

        }
    }
}
