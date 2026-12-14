using System;
using System.Collections.Generic;
namespace SkyRoute.DataStructures;

/* LIFO
 Kullanıcı rezervasyon işlemlerinde en son alınan bileti O(1)
 sabit sürede geri almayı ve geri alınan işlemi tekrar ileri almayı sağlama
 */
public class CustomStack<T>
{
    private readonly List<T> _items = new();

    public int Count => _items.Count;
    public bool IsEmpty => _items.Count == 0;

    public void Push(T item)
    {
        _items.Add(item);
    }

    public T Pop()
    {
        if (IsEmpty)
        {
            throw new InvalidOperationException("Stack is empty");
        }
        int lastIndex = _items.Count - 1;
        T topItem = _items[lastIndex];
        _items.RemoveAt(lastIndex);
        return topItem;
    }
    public T Peek()
    {
        if (IsEmpty)
        {
            throw new InvalidOperationException("Stack is empty.");
        }
        return _items[_items.Count - 1];
    }
    public void Clear()
    {
        _items.Clear();
    }

}