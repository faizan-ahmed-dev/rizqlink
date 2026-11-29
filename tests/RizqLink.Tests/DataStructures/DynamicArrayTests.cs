using RizqLink.Core.DataStructures.Linear;

namespace RizqLink.Tests.DataStructures;

public class DynamicArrayTests
{
    // ---------- edge cases ----------

    [Fact]
    public void NewArray_IsEmpty()
    {
        var a = new DynamicArray<int>();
        Assert.Equal(0, a.Count);
        Assert.Empty(a.ToArray());
    }

    [Fact]
    public void InvalidCapacity_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new DynamicArray<int>(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new DynamicArray<int>(-5));
    }

    [Fact]
    public void Indexer_OutOfRange_Throws()
    {
        var a = new DynamicArray<int>();
        Assert.Throws<ArgumentOutOfRangeException>(() => a[0]);   // empty
        a.Add(1);
        Assert.Throws<ArgumentOutOfRangeException>(() => a[1]);
        Assert.Throws<ArgumentOutOfRangeException>(() => a[-1]);
    }

    [Fact]
    public void SingleElement_AddThenRemove()
    {
        var a = new DynamicArray<int>();
        a.Add(7);
        Assert.Equal(7, a[0]);
        a.RemoveAt(0);
        Assert.Equal(0, a.Count);
    }

    [Fact]
    public void RemoveAt_OnEmpty_Throws()
    {
        var a = new DynamicArray<int>();
        Assert.Throws<ArgumentOutOfRangeException>(() => a.RemoveAt(0));
    }

    [Fact]
    public void Insert_AtEnd_WorksLikeAdd()
    {
        var a = new DynamicArray<int>();
        a.Insert(0, 1);
        a.Insert(1, 2);
        Assert.Equal(new[] { 1, 2 }, a.ToArray());
        Assert.Throws<ArgumentOutOfRangeException>(() => a.Insert(3, 9));
    }

    [Fact]
    public void Duplicates_AreKept_IndexOfReturnsFirst()
    {
        var a = new DynamicArray<int>();
        a.Add(5); a.Add(5); a.Add(5);
        Assert.Equal(3, a.Count);
        Assert.Equal(0, a.IndexOf(5));
        Assert.Equal(-1, a.IndexOf(99));
        Assert.True(a.Contains(5));
        Assert.False(a.Contains(99));
    }

    [Fact]
    public void Clear_ResetsCount_AndArrayIsReusable()
    {
        var a = new DynamicArray<int>();
        a.Add(1); a.Add(2);
        a.Clear();
        Assert.Equal(0, a.Count);
        a.Add(3);
        Assert.Equal(new[] { 3 }, a.ToArray());
    }

    // ---------- resizing ----------

    [Fact]
    public void Grow_DoublesCapacity_AndKeepsOrder()
    {
        var a = new DynamicArray<int>(4);
        for (int i = 0; i < 4; i++) a.Add(i);
        Assert.Equal(4, a.Capacity);          // full, not grown yet
        a.Add(4);                             // 5th item triggers growth
        Assert.Equal(8, a.Capacity);
        Assert.Equal(new[] { 0, 1, 2, 3, 4 }, a.ToArray());
    }

    [Fact]
    public void ThousandAdds_CapacityIs1024()
    {
        var a = new DynamicArray<int>();      // starts at 4
        for (int i = 0; i < 1000; i++) a.Add(i);
        Assert.Equal(1000, a.Count);
        Assert.Equal(1024, a.Capacity);       // 4 -> 8 -> ... -> 1024
    }

    // ---------- shifting ----------

    [Fact]
    public void Insert_InMiddle_ShiftsRight()
    {
        var a = new DynamicArray<int>();
        a.Add(1); a.Add(2); a.Add(4);
        a.Insert(2, 3);
        Assert.Equal(new[] { 1, 2, 3, 4 }, a.ToArray());
    }

    [Fact]
    public void RemoveAt_InMiddle_ShiftsLeft()
    {
        var a = new DynamicArray<int>();
        for (int i = 1; i <= 5; i++) a.Add(i);
        a.RemoveAt(1);
        Assert.Equal(new[] { 1, 3, 4, 5 }, a.ToArray());
    }

    // ---------- oracle test: compare against List<int> ----------

    [Fact]
    public void RandomOperations_MatchListOracle()
    {
        var rng = new Random(42);             // fixed seed = repeatable
        var mine = new DynamicArray<int>();
        var oracle = new List<int>();         // library class used ONLY as the oracle

        for (int step = 0; step < 5000; step++)
        {
            int op = rng.Next(3);
            if (op == 0 || oracle.Count == 0)
            {
                int v = rng.Next(1000);
                mine.Add(v); oracle.Add(v);
            }
            else if (op == 1)
            {
                int i = rng.Next(oracle.Count + 1);
                int v = rng.Next(1000);
                mine.Insert(i, v); oracle.Insert(i, v);
            }
            else
            {
                int i = rng.Next(oracle.Count);
                mine.RemoveAt(i); oracle.RemoveAt(i);
            }
            Assert.Equal(oracle.Count, mine.Count);
        }

        Assert.Equal(oracle.ToArray(), mine.ToArray());
    }
}
