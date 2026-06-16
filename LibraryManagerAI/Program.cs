namespace LibraryManagerAI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== 📚 LibraryManagerAI ===\n");

            // Créer le service
            LibraryService service = new LibraryService();

            // Ajouter des livres
            service.AddBook(new Book
            {
                Id = 1,
                Title = "Le Petit Prince",
                Author = "Saint-Exupéry",
                Year = 1943,
                Available = true
            });

            service.AddBook(new Book
            {
                Id = 2,
                Title = "1984",
                Author = "George Orwell",
                Year = 1949,
                Available = false
            });

            service.AddBook(new Book
            {
                Id = 3,
                Title = "Clean Code",
                Author = "Robert C. Martin",
                Year = 2008,
                Available = true
            });

            // Afficher tous les livres
            Console.WriteLine("📖 Tous les livres :");
            foreach (var book in service.GetBooks())
            {
                Console.WriteLine(book.GetDescription());
            }

            // Afficher les livres disponibles
            Console.WriteLine("\n✅ Livres disponibles :");
            foreach (var book in service.GetAvailableBooks())
            {
                Console.WriteLine(book.GetDescription());
            }

            // Compter les disponibles
            Console.WriteLine($"\n📊 Livres disponibles : {service.CountAvailableBooks()}");

            // Test refactoring (Partie 4)
            Console.WriteLine("\n🔧 Test Refactoring :");
            Book testBook = new Book { Title = "1984" };
            bool result = service.HasMatchingTitle(testBook, "1984");
            Console.WriteLine($"HasMatchingTitle('1984') = {result}");

            Console.WriteLine("\nAppuyez sur une touche pour quitter...");
            Console.ReadKey();
        }
    }
}