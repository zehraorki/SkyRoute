using SkyRoute.Models;
namespace SkyRoute.DataStructures;

/*
 sadece yazılan harf sayısı kadar adımda (O(m)) ilgili havalimanlarını 
 anında getiren hızlı otomatik tamamlama
 */
public class AirportTrie
{
    private readonly TrieNode _root = new();

    private static string NormalizeText(string text)
    {
        return text.Trim()
            .Replace('İ', 'i').Replace('I', 'i').Replace('ı', 'i')
            .Replace('Ş', 's').Replace('ş', 's')
            .Replace('Ğ', 'g').Replace('ğ', 'g')
            .Replace('Ü', 'u').Replace('ü', 'u')
            .Replace('Ö', 'o').Replace('ö', 'o')
            .Replace('Ç', 'c').Replace('ç', 'c')
            .ToLowerInvariant();
    }
    // harf harf ağaca ekler, son düğüme havalimanını bağlar
    private void InsertWord(string word, Airport airport)
    {
        word = NormalizeText(word);
        if (string.IsNullOrWhiteSpace(word)) return;
        TrieNode current = _root;
        foreach (char c in word)
        {
            if (!current.Children.ContainsKey(c))
            {
                current.Children[c]= new TrieNode();
            }
            current = current.Children[c];
        }
        current.IsEndOfWord = true;
        if (!current.Airports.Contains(airport))
        {
            current.Airports.Add(airport);
        }
    }
    // havalimanını adı, kodu, ülkesi ve şehri olmak üzere 4 farklı daldan ayrı ayrı ekler
    public void InsertAirport(Airport airport)
    {
        InsertWord(airport.Name, airport);
        InsertWord(airport.Code, airport);
        InsertWord(airport.Country, airport);
        InsertWord(airport.City, airport);
    }
    // O(m) sürede bulur tüm havalimanlarını
    public List<Airport> SearchByPrefix(string prefix)
    {
        if (string.IsNullOrWhiteSpace(prefix)) 
            return new List<Airport>();
        
        prefix = NormalizeText(prefix);
        TrieNode current = _root;
        
        foreach (char c in prefix)
        {
            if (!current.Children.ContainsKey(c))
            {
                return new List<Airport>();
            }
            current=current.Children[c];
        }

        // tekrarı önler
        HashSet<Airport> results = new();
        CollectAllAirports(current, results);
        return results.ToList();
    }
    // tüm yaprakları DFS ile dolaşır
    private void CollectAllAirports(TrieNode node, HashSet<Airport> results)
    {
        if (node.IsEndOfWord)
        {
            foreach (var airport in node.Airports)
            {
                results.Add(airport);
            }
        }
        foreach (var childNode in node.Children.Values)
        {
            CollectAllAirports(childNode, results);
        }
    }
}