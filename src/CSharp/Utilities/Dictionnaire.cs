using System;
using System.Collections.Generic;

namespace MachineLearningApp
{
    public class Dictionnaire<TKey, TValue>
    {
        // les dictionnaires

        Dictionary<string, int> Inventaire = new Dictionary<string, int>
        {
        {"Pomme", 10},
        {"Banane", 20},
        {"Orange", 15},
        {"Fraise", 5},
        {"Kiwi", 8},
        {"Mangue", 12}
        };

        // Traduction: mapping des noms de fruits vers l'anglais (exemple)
        Dictionary<string, string> Traduction = new Dictionary<string, string>
        {
            {"Pomme", "Apple"},
            {"Banane", "Banana"},
            {"Orange", "Orange"},
            {"Fraise", "Strawberry"},
            {"Kiwi", "Kiwi"},
            {"Mangue", "Mango"}
        };

        // Dictionnaire combiné (initialisé dans le constructeur)
        Dictionary<string, object> Dictionnair_3 = null;

        public Dictionnaire()
        {
            // initialisation des objets dépendant d'autres champs
            Dictionnair_3 = new Dictionary<string, object>
            {
                {"traduction", Traduction},
                {"inventaire", Inventaire}
            };
        }

        // Exemple d'opérations déplacées dans une méthode pour éviter d'avoir du code exécutable au niveau de la classe
        public void Demo()
        {
            Console.WriteLine(Inventaire["Pomme"]); // 10
            Inventaire["Pomme"] = 15; // Mise à jour de la quantité de pommes
            Console.WriteLine(Inventaire["Pomme"]); // 15

            Inventaire.Add("Ananas", 120); // Ajout d'un nouvel élément
            Console.WriteLine(Inventaire["Ananas"]); // 120

            // Les lignes suivantes sont des exemples/commentaires :
            // Inventaire.Remove("Ananas"); // Supprimer l'élément "Ananas"
            // Console.WriteLine(Inventaire.ContainsKey("Ananas")); // false
            // Inventaire.GetEnumerator(); // Obtenir un énumérateur pour parcourir le dictionnaire
            // Inventaire.Keys; // Obtenir une collection de toutes les clés du dictionnaire
            // Inventaire.Values; // Obtenir une collection de toutes les valeurs du dictionnaire
            // Inventaire.Count; // Obtenir le nombre d'éléments dans le dictionnaire
            // Inventaire.Equals(Inventaire); // Vérifier si deux dictionnaires sont égaux
            // Inventaire.OrderBy(kv => kv.Key); // Trier le dictionnaire par clé
            // Inventaire.Where(kv => kv.Value > 10); // Filtrer les éléments du dictionnaire où la valeur est supérieure à 10
            // Inventaire.Select(kv => kv.Key); // Sélectionner uniquement les clés du dictionnaire
            // TODO: 'anotherDictionary' n'est pas défini. Corriger ou supprimer cette ligne.
            // Inventaire.UnionBy(kv => kv.Key, anotherDictionary); // Combiner deux dictionnaires en utilisant les clés comme critère d'union
        }
    }
}
