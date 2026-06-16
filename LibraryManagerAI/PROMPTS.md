# PROMPTS.md — LibraryManagerAI

## Prompt 1 — Création de la classe Book

**Rôle :** Tu es un développeur C# senior spécialisé en architecture logicielle.

**Contexte :** Je développe une application console de gestion de bibliothèque
en C# .NET 8. L'application doit gérer un catalogue de livres.

**Tâche :** Crée une classe Book avec les propriétés Id, Title, Author,
Year, Available et une méthode GetDescription() documentée en XML.

**Contraintes :**
- Utiliser C# avec les bonnes pratiques
- Documenter avec des commentaires XML /// 
- La méthode GetDescription() retourne une chaîne lisible

**Résultat attendu :** Une classe C# complète, propre et documentée.

---

## Prompt 2 — Création du service LibraryService

**Rôle :** Tu es un développeur C# expert en conception de services métier.

**Contexte :** J'ai déjà une classe Book. Je dois créer un service qui
gère une collection de livres en mémoire.

**Tâche :** Crée la classe LibraryService avec les méthodes :
AddBook(), GetBooks(), GetAvailableBooks() et CountAvailableBooks().

**Contraintes :**
- Utiliser une List<Book> comme stockage en mémoire
- Chaque méthode doit avoir un rôle précis et clair
- Pas de base de données, tout en mémoire

**Résultat attendu :** Un service complet et fonctionnel.

---

## Prompt 3 — Refactoring de code

**Rôle :** Tu es un expert en refactoring et qualité de code C#.

**Contexte :** J'ai un bout de code mal écrit que je dois améliorer.

**Tâche :** Refactorise ce code :
public bool Check(Book b,string t){if(b.Title==t)return true;else return
false;Console.WriteLine("ok");}

**Contraintes :**
- Respecter les conventions de nommage C#
- Supprimer le code mort (unreachable)
- Rendre le code lisible et maintenable

**Résultat attendu :** Code propre avec explication des changements.

---

## Prompt 4 — Sécurité et injection SQL

**Rôle :** Tu es un expert en cybersécurité et développement C# sécurisé.

**Contexte :** J'ai trouvé ce code dans mon application :
string query = $"SELECT * FROM Books WHERE Title='{title}'";

**Tâche :** Identifie la faille de sécurité, explique-la et propose
une version corrigée.

**Contraintes :**
- Expliquer clairement la faille (injection SQL)
- Proposer une correction avec des paramètres SQL
- Code corrigé en C#

**Résultat attendu :** Analyse de la faille + code sécurisé corrigé.