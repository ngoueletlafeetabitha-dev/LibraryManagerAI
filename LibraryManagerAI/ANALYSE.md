# ANALYSE.md — Refactoring avec IA

## Code original (donné par le sujet)
public bool Check(Book b,string t){if(b.Title==t)return true;else return false;Console.WriteLine("ok");}

## Problèmes identifiés
- Noms trop courts : b, t
- Code mort : Console.WriteLine("ok") n'est jamais exécuté
- Logique inutilement longue (if true return true else return false)
- Pas de commentaires

## Propositions de l'IA

### ✅ ACCEPTÉES

1. Renommer la méthode Check → HasMatchingTitle (plus clair)
2. Renommer les paramètres b → book, t → title
3. Simplifier : return book.Title == title; (au lieu du if/else)
4. Supprimer Console.WriteLine("ok") car code mort
5. Ajouter la documentation XML ///

### ❌ REFUSÉES

1. Rendre la méthode statique → refusé car pas nécessaire ici
2. Ignorer la casse (OrdinalIgnoreCase) → refusé, le sujet
   ne le demande pas

## Code refactorisé final

/// <summary>
/// Vérifie si le titre du livre correspond au titre recherché.
/// </summary>
/// <param name="book">Le livre à vérifier.</param>
/// <param name="title">Le titre recherché.</param>
/// <returns>True si les titres correspondent, sinon False.</returns>
public bool HasMatchingTitle(Book book, string title)
{
    return book.Title == title;
}
// ❌ CODE DANGEREUX — NE PAS UTILISER
// string query = $"SELECT * FROM Books WHERE Title='{title}'";

// ✅ CODE SÉCURISÉ — Avec paramètres SQL
string query = "SELECT * FROM Books WHERE Title = @title";

using (SqlCommand command = new SqlCommand(query, connection))
{
    command.Parameters.AddWithValue("@title", title);
    // Exécuter la commande ici...
}