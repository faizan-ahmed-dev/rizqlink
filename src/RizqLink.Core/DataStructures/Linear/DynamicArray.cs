using System.Collections;

namespace RizqLink.Core.DataStructures.Linear;

/// <summary>
/// A resizable array built on top of a plain fixed-size array (T[]).
/// Invariants:
///   1. 0 <= _count <= _items.Length
///   2. The elements live in positions 0 .. _count-1, with no gaps.
///   3. Positions _count .. _items.Length-1 hold default(T) (unused).
/// </summary>
public class DynamicArray<T> : IEnumerable<T>
{
    private const int DefaultCapacity = 4;

    private T[] _items;
    private int _count;

    public DynamicArray(int capacity = DefaultCapacity)
    {
        if (capacity < 1)
            throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be at least 1.");
        _items = new T[capacity];
        _count = 0;
    }

    public int Count => _count;
    public int Capacity => _items.Length;

    public T this[int index]
    {
        get { CheckIndex(index); return _items[index]; }
        set { CheckIndex(index); _items[index] = value; }
    }

    /// <summary>Add at the end. O(1) amortized, O(n) when it has to grow.</summary>
    public void Add(T item)
    {
        if (_count == _items.Length)
            Grow();
        _items[_count] = item;
        _count++;
    }

    /// <summary>Insert at index, shifting later items right. O(n).</summary>
    public void Insert(int index, T item)
    {
        if (index < 0 || index > _count)   // index == _count is allowed (same as Add)
            throw new ArgumentOutOfRangeException(nameof(index));
        if (_count == _items.Length)
            Grow();
        for (int i = _count; i > index; i--)
            _items[i] = _items[i - 1];
        _items[index] = item;
        _count++;
    }

    /// <summary>Remove at index, shifting later items left. O(n).</summary>
    public void RemoveAt(int index)
    {
        CheckIndex(index);
        for (int i = index; i < _count - 1; i++)
            _items[i] = _items[i + 1];
        _count--;
        _items[_count] = default!;   // keep invariant 3
    }

    /// <summary>Linear search. Returns -1 if not found. O(n).</summary>
    public int IndexOf(T item)
    {
        var comparer = EqualityComparer<T>.Default;
        for (int i = 0; i < _count; i++)
        {
            if (comparer.Equals(_items[i], item))
                return i;
        }
        return -1;
    }

    public bool Contains(T item) => IndexOf(item) >= 0;

    public void Clear()
    {
        for (int i = 0; i < _count; i++)
            _items[i] = default!;
        _count = 0;
    }

    public T[] ToArray()
    {
        var copy = new T[_count];
        for (int i = 0; i < _count; i++)
            copy[i] = _items[i];
        return copy;
    }

    public IEnumerator<T> GetEnumerator()
    {
        for (int i = 0; i < _count; i++)
            yield return _items[i];
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    // Double the capacity and copy everything across. O(n).
    private void Grow()
    {
        var bigger = new T[_items.Length * 2];
        for (int i = 0; i < _count; i++)
            bigger[i] = _items[i];
        _items = bigger;
    }

    private void CheckIndex(int index)
    {
        if (index < 0 || index >= _count)
            throw new ArgumentOutOfRangeException(nameof(index));
    }
}
