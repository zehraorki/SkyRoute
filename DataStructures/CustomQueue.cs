using System.Collections.Generic;
namespace SkyRoute.DataStructures;

/* FIFO
 Koltuk iptal edildiğinde sıradaki ilk yolcuyu O(1)
 sabit sürede otomatik olarak koltuğa atar
 */
public class CustomQueue<T>
{
    // çift yönlü bağlı liste sayesinde kaydırma işlemine gerek kalmadı (O(1) sürede)
    private readonly LinkedList<T> _items = new();

    public int Count => _items.Count;
    public bool IsEmpty => _items.Count == 0;

    public void Enqueue(T item)
    {
        _items.AddLast(item);
    }

    public T Dequeue()
    {
        if (IsEmpty)
        {
            throw new InvalidOperationException("Queue is empty");
        }
        var item = _items.First!.Value;
        _items.RemoveFirst();
        return item;
    }
    public T Peek()
    {
        if (IsEmpty)
        {
            throw new InvalidOperationException("Queue is empty");
        }
        return _items.First!.Value;
    }
    public void Clear()
    {
        _items.Clear();
    }

}