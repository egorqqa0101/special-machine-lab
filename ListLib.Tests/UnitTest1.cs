using System;
using System.Collections.Generic;
using ListLib;
using Xunit;

namespace ListLib.Tests
{
    public class ListLibSortTests
    {
        private class StringLengthComparer : IComparer<string>
        {
            public int Compare(string? x, string? y)
            {
                if (x == null && y == null) return 0;
                if (x == null) return -1;
                if (y == null) return 1;
                return x.Length.CompareTo(y.Length);
            }
        }

        [Fact]
        public void Sort_NullComparer_ThrowsArgumentNullException()
        {
            var list = new ListLib<int>(new[] { 3, 1, 2 });
            Assert.Throws<ArgumentNullException>(() => list.Sort(null!));
        }

        [Fact]
        public void Sort_EmptyList_RemainsEmpty()
        {
            var list = new ListLib<int>();
            list.Sort(Comparer<int>.Default);
            Assert.Empty(list);
            Assert.Equal(0, list.Count);
        }

        [Fact]
        public void Sort_SingleElement_RemainsSame()
        {
            var list = new ListLib<int>(new[] { 42 });
            list.Sort(Comparer<int>.Default);
            Assert.Equal(new[] { 42 }, list);
        }

        [Fact]
        public void Sort_AlreadySorted_RemainsSame()
        {
            var list = new ListLib<int>(new[] { 1, 2, 3, 4, 5 });
            list.Sort(Comparer<int>.Default);
            Assert.Equal(new[] { 1, 2, 3, 4, 5 }, list);
        }

        [Fact]
        public void Sort_ReverseSorted_SortsAscending()
        {
            var list = new ListLib<int>(new[] { 5, 4, 3, 2, 1 });
            list.Sort(Comparer<int>.Default);
            Assert.Equal(new[] { 1, 2, 3, 4, 5 }, list);
        }

        [Fact]
        public void Sort_WithDuplicates_SortsAscending()
        {
            var list = new ListLib<int>(new[] { 3, 1, 4, 1, 5, 9, 2, 6, 5 });
            list.Sort(Comparer<int>.Default);
            Assert.Equal(new[] { 1, 1, 2, 3, 4, 5, 5, 6, 9 }, list);
        }

        [Fact]
        public void Sort_CustomComparer_SortsAccordingToComparer()
        {
            var list = new ListLib<string>(new[] { "apple", "hi", "banana", "a" });
            list.Sort(new StringLengthComparer());
            Assert.Equal(new[] { "a", "hi", "apple", "banana" }, list);
        }

        [Fact]
        public void Sort_AddAfterSort_AppendsToNewTail()
        {
            var list = new ListLib<int>(new[] { 30, 10, 20 });
            list.Sort(Comparer<int>.Default);
            list.Add(25);
            Assert.Equal(new[] { 10, 20, 30, 25 }, list);
            Assert.Equal(4, list.Count);
        }
    }
}
