namespace SkyRoute.DataStructures;

public class CustomMinHeap<T>
{
    private readonly List<(T Item, double Priority)> _heap = new();
    public int Count => _heap.Count;
    public bool IsEmpty => _heap.Count == 0;
    
    public void Enqueue(T item,double priority)
    {
        _heap.Add((item, priority));
        HeapifyUp(_heap.Count - 1);
    }
    public T Dequeue()
    {
        if (IsEmpty)
        {
            throw new InvalidOperationException("Heap is empty.");
        }
        T minItem= _heap[0].Item;
        int lastIndex = _heap.Count - 1;
        _heap[0] = _heap[lastIndex];
        _heap.RemoveAt(lastIndex);
        if (!IsEmpty)
        {
            HeapifyDown(0);
        }

        return minItem;
    }

    public T Peek()
    {
        if (IsEmpty)
        {
            throw new InvalidOperationException("Heap is empty.");
        }

        return _heap[0].Item;
    }

    private void HeapifyUp(int index)
    {
        while (index > 0)
        {
            int parentIndex = (index - 1) / 2;
            if (_heap[index].Priority < _heap[parentIndex].Priority)
            {
                Swap(index, parentIndex);
                index = parentIndex;
            }
            else break;
        }
        
    }

    private void HeapifyDown(int index)
    {
        while (true)
        {
            int leftChild = index * 2 + 1;
            int rightChild = index * 2 + 2;
            int smallest = index;
            
            if(leftChild < _heap.Count && _heap[leftChild].Priority < _heap[smallest].Priority)
                smallest = leftChild;
            if(rightChild < _heap.Count && _heap[rightChild].Priority < _heap[smallest].Priority)
                smallest = rightChild;
            if (smallest != index)
            {
                Swap(index, smallest);
                index = smallest;
            }
            else break;
        }
    }
    private void Swap(int i,int j)
    {
        (_heap[i], _heap[j]) = (_heap[j], _heap[i]);
    }
}