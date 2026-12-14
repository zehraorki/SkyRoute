using SkyRoute.Models;
namespace SkyRoute.DataStructures;

public class TicketAvlTree
{
    private TicketAvlNode?  _root;
    public TicketAvlNode? Root => _root;
    public int Count { get; private set; }

    public List<Ticket> GetAllTickets()
    {
        var list = new List<Ticket>();
        InOrderTraversal(_root, list);
        return list;
    }
    private void InOrderTraversal(TicketAvlNode? node, List<Ticket> list)
    {
        if (node == null) return;
        InOrderTraversal(node.Left, list);
        list.Add(node.Data);
        InOrderTraversal(node.Right, list);
    }

    private int GetHeight(TicketAvlNode? node)
    {
        if (node == null) return 0;
        else return node.Height;
    }
    private int GetBalance(TicketAvlNode? node)
    {
        if (node == null) return 0;
        else return GetHeight(node.Left) - GetHeight(node.Right);
    }

    private TicketAvlNode RightRotate(TicketAvlNode y)
    {
        TicketAvlNode x = y.Left;
        TicketAvlNode? T2 = x.Right;

        x.Right = y;
        y.Left = T2;
        y.Height = Math.Max(GetHeight(y.Left),GetHeight(y.Right)) + 1;
        x.Height = Math.Max(GetHeight(x.Right),GetHeight(x.Left)) + 1;
        return x;
    }
    private TicketAvlNode LeftRotate(TicketAvlNode x)
    {
        TicketAvlNode y = x.Right!;
        TicketAvlNode? T2 = y.Left;

        y.Left = x;
        x.Right = T2;
        x.Height = Math.Max(GetHeight(x.Right),GetHeight(x.Left)) + 1;
        y.Height = Math.Max(GetHeight(y.Left),GetHeight(y.Right)) + 1;
        return y;
    }

    public void Insert(Ticket ticket)
    {
        if (ticket == null || string.IsNullOrWhiteSpace(ticket.PnrCode)) return;
        _root = InsertRecursive(_root, ticket);
    }

    private TicketAvlNode InsertRecursive(TicketAvlNode? node, Ticket ticket)
    {
        if (node == null)
        {
            Count++;
            return  new TicketAvlNode(ticket);
        }
        int compare = string.Compare(ticket.PnrCode,node.Data.PnrCode,StringComparison.OrdinalIgnoreCase);
        if(compare<0) node.Left = InsertRecursive(node.Left, ticket);
        else if(compare>0) node.Right = InsertRecursive(node.Right, ticket);
        else
        {
            node.Data = ticket;
            return node;
        }
        node.Height = Math.Max(GetHeight(node.Left), GetHeight(node.Right)) + 1;
        int balance = GetBalance(node);
        
        if (balance > 1 && string.Compare(ticket.PnrCode, node.Left!.Data.PnrCode, StringComparison.OrdinalIgnoreCase) < 0)
        {
            return RightRotate(node);
        }

        if (balance < -1 && string.Compare(ticket.PnrCode, node.Right!.Data.PnrCode, StringComparison.OrdinalIgnoreCase) > 0)
        {
            return LeftRotate(node);
        }

        if (balance > 1 && string.Compare(ticket.PnrCode, node.Left!.Data.PnrCode, StringComparison.OrdinalIgnoreCase) > 0)
        {
            node.Left = LeftRotate(node.Left!);
            return RightRotate(node);
        }

        if (balance < -1 && string.Compare(ticket.PnrCode, node.Right!.Data.PnrCode, StringComparison.OrdinalIgnoreCase) < 0)
        {
            node.Right = RightRotate(node.Right!);
            return LeftRotate(node);
        }
        return node;
    }

    public Ticket? Search(string pnrCode)
    {
        if (string.IsNullOrWhiteSpace(pnrCode)) return null;

        TicketAvlNode? current = _root;

        while (current != null)
        {
            int compare = string.Compare(pnrCode.Trim(), current.Data.PnrCode, StringComparison.OrdinalIgnoreCase);

            if (compare == 0)
            {
                return current.Data; 
            }
            else if (compare < 0)
            {
                current = current.Left; 
            }
            else
            {
                current = current.Right; 
            }
        }
        return null;
    }

    public void Delete(string pnrCode)
    {
        if (string.IsNullOrWhiteSpace(pnrCode)) return;
        _root = DeleteRecursive(_root, pnrCode.Trim());
    }

    private TicketAvlNode? DeleteRecursive(TicketAvlNode? node, string pnrCode)
    {
        if (node == null) return null;
        int compare = string.Compare(pnrCode, node.Data.PnrCode, StringComparison.OrdinalIgnoreCase);
        if(compare<0) node.Left = DeleteRecursive(node.Left, pnrCode);
        else if(compare>0) node.Right = DeleteRecursive(node.Right, pnrCode);
        else
        {
            if (node.Left == null || node.Right == null)
            {
                Count--;
                TicketAvlNode? temp = node.Left ?? node.Right;
                return temp;
            }
            else
            {
                TicketAvlNode? temp =GetMinValueNode(node.Right!);
                node.Data = temp.Data;
                node.Right = DeleteRecursive(node.Right, temp.Data.PnrCode);
            }
        }
        node.Height = Math.Max(GetHeight(node.Left), GetHeight(node.Right)) + 1;
        int balance  = GetBalance(node);
        
        if (balance > 1 && GetBalance(node.Left) >= 0) return RightRotate(node);
        if (balance > 1 && GetBalance(node.Left) < 0)
        {
            node.Left = LeftRotate(node.Left!);
            return RightRotate(node);
        }
        if (balance < -1 && GetBalance(node.Right) <= 0) return LeftRotate(node);
        if (balance < -1 && GetBalance(node.Right) > 0)
        {
            node.Right= RightRotate(node.Right!);
            return LeftRotate(node);
        }
        return node;
    }
    private TicketAvlNode GetMinValueNode(TicketAvlNode node)
    {
        TicketAvlNode current = node;
        while (current.Left != null)
        {
            current = current.Left;
        }
        return current;
    }
    
}