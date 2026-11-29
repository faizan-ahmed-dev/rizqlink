namespace RizqLink.Core.DataStructures.Linear;

public class CustomStack<T>
{
    private class Node
    {
        public T Value;
        public Node? Next;

        public Node(T value, Node? next)
        {
            Value = value;
            Next = next;
        }
    }

    private Node? _top;   // sabse upar wala (latest) element
    private int _count;

    public int Count => _count;
    public bool IsEmpty => _count == 0;

    public void Push(T item)
    {
        _top = new Node(item, _top);   // naya node purane top ke upar
        _count++;
    }

    public T Pop()
    {
        if (_top == null)
            throw new InvalidOperationException("Stack is empty.");

        T value = _top.Value;
        _top = _top.Next;              // top ek neeche khisak gaya
        _count--;
        return value;
    }

    public T Peek()
    {
        if (_top == null)
            throw new InvalidOperationException("Stack is empty.");

        return _top.Value;
    }

    public void Clear()
    {
        _top = null;
        _count = 0;
    }
}