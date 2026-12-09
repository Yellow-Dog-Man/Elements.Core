using C5;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Elements.Core
{
    public class IntegerRangeList<T> : IEnumerable<T>
    {
        readonly struct RangeItem : IComparable<RangeItem>
        {
            public readonly T item;

            public int StartIndex => _startIndex;
            public int Length => _length;
            public int EndIndex => _startIndex + _length;

            readonly int _startIndex;
            readonly int _length;

            public RangeItem(T item, int start, int length)
            {
                this.item = item;

                _startIndex = start;
                _length = length;
            }

            public int CompareTo(RangeItem other) => StartIndex.CompareTo(other.StartIndex);
        }

        TreeBag<RangeItem> _tree = new TreeBag<RangeItem>();

        public int Count => _tree.Count;

        public bool TryGetItemAt(int position, out T item)
        {
            if(TryGetRangeItemAt(position, out var rangeItem))
            {
                item = rangeItem.item;
                return true;
            }

            item = default;
            return false;
        }

        bool TryGetRangeItemAt(int position, out RangeItem rangeItem)
        {
            if (!_tree.TryWeakPredecessor(new RangeItem(default, position, 1), out rangeItem))
                return false;

            // Check if it's within the range
            if (position >= rangeItem.EndIndex)
                return false;

            return true;
        }

        public void Add(T item, int startIndex, int length)
        {
            if(!TryAdd(item, startIndex, length))
                throw new InvalidOperationException($"startIndex is already occupied");
        }

        public bool TryAdd(T item, int startIndex, int length)
        {
            // Check for collision
            if (TryGetRangeItemAt(startIndex, out _))
                return false;

            var rangeItem = new RangeItem(item, startIndex, length);

            _tree.Add(rangeItem);

            return true;
        }

        public IEnumerator<T> GetEnumerator()
        {
            foreach (var item in _tree)
                yield return item.item;
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
