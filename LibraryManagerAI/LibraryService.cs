namespace LibraryManagerAI
{
    /// <summary>
    /// Service de gestion de la bibliothèque.
    /// Gère la liste des livres en mémoire.
    /// </summary>
    public class LibraryService
    {
        // Liste privée qui stocke tous les livres
        private List<Book> _books = new List<Book>();

        /// <summary>
        /// Ajoute un livre à la bibliothèque.
        /// </summary>
        /// <param name="book">Le livre à ajouter.</param>
        public void AddBook(Book book)
        {
            _books.Add(book);
            Console.WriteLine($"✅ Livre ajouté : {book.Title}");
        }

        /// <summary>
        /// Retourne tous les livres de la bibliothèque.
        /// </summary>
        /// <returns>Liste de tous les livres.</returns>
        public List<Book> GetBooks()
        {
            return _books;
        }

        /// <summary>
        /// Retourne uniquement les livres disponibles.
        /// </summary>
        /// <returns>Liste des livres disponibles.</returns>
        public List<Book> GetAvailableBooks()
        {
            return _books.Where(b => b.Available).ToList();
        }

        /// <summary>
        /// Compte le nombre de livres disponibles.
        /// </summary>
        /// <returns>Nombre de livres disponibles.</returns>
        public int CountAvailableBooks()
        {
            return _books.Count(b => b.Available);
        }

        /// <summary>
        /// Vérifie si le titre d'un livre correspond au titre recherché.
        /// </summary>
        public bool HasMatchingTitle(Book book, string title)
        {
            return book.Title == title;
        }
    }
}