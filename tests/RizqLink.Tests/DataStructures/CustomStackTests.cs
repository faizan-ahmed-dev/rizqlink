using RizqLink.Core.DataStructures.Linear;
using Xunit;

namespace RizqLink.Tests.DataStructures;

public class CustomStackTests
{
    [Fact]
    public void NewStack_IsEmpty()
    {
        var s = new CustomStack<int>();
        Assert.True(s.IsEmpty);
        Assert.Equal(0, s.Count);
    }

    [Fact]
    public void Pop_OnEmpty_Throws()
    {
        var s = new CustomStack<int>();
        Assert.Throws<InvalidOperationException>(() => s.Pop());
    }

    [Fact]
    public void Peek_OnEmpty_Throws()
    {
        var s = new CustomStack<int>();
        Assert.Throws<InvalidOperationException>(() => s.Peek());
    }

    [Fact]
    public void Pop_ReturnsItemsInReverseOrder()
    {
        var s = new CustomStack<int>();
        s.Push(1);
        s.Push(2);
        s.Push(3);

        Assert.Equal(3, s.Pop());
        Assert.Equal(2, s.Pop());
        Assert.Equal(1, s.Pop());
        Assert.True(s.IsEmpty);
    }

    [Fact]
    public void Peek_DoesNotRemoveItem()
    {
        var s = new CustomStack<string>();
        s.Push("a");

        Assert.Equal("a", s.Peek());
        Assert.Equal(1, s.Count);
    }

    [Fact]
    public void Clear_EmptiesStack()
    {
        var s = new CustomStack<int>();
        s.Push(1);
        s.Push(2);
        s.Clear();

        Assert.True(s.IsEmpty);
        Assert.Throws<InvalidOperationException>(() => s.Pop());
    }

    [Fact]
    public void RandomOperations_MatchBuiltInStack()
    {
        var mine = new CustomStack<int>();
        var oracle = new Stack<int>();   // sirf test mein comparison ke liye
        var rng = new Random(42);        // fixed seed, har baar same result

        for (int i = 0; i < 10000; i++)
        {
            if (oracle.Count == 0 || rng.Next(100) < 60)
            {
                int v = rng.Next();
                mine.Push(v);
                oracle.Push(v);
            }
            else
            {
                Assert.Equal(oracle.Pop(), mine.Pop());
            }

            Assert.Equal(oracle.Count, mine.Count);
            if (oracle.Count > 0)
                Assert.Equal(oracle.Peek(), mine.Peek());
        }
    }
}