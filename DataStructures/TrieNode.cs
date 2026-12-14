using SkyRoute.Models;

namespace SkyRoute.DataStructures;

// AirportTrie içerisindeki tek bir karakter düğümünü temsil eder.
public class TrieNode
{
    public Dictionary<char,TrieNode> Children { get; set; } = new();
    public bool IsEndOfWord { get; set; }
    public List<Airport> Airports { get; set; } = new();
}