using SkyRoute.Models;

namespace SkyRoute.DataStructures;

// Dengeli ikili arama ağacı içerisindeki tek bir bilet düğümünü temsil eder.
public class TicketAvlNode
{
    public Ticket Data{get; set;}
    public TicketAvlNode? Left { get; set; }
    public TicketAvlNode? Right { get; set; }
    public int Height { get; set; } = 1;

    public TicketAvlNode(Ticket data)
    {
        Data = data;
    }
}