namespace LibraryManagerAI
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int Year { get; set; }
        public bool Available { get; set; }

        public string GetDescription()
        {
            string disponibilite = Available ? "Disponible" : "Non disponible";
            return $"[{Id}] \"{Title}\" par {Author} ({Year}) — {disponibilite}";
        }
    }
}