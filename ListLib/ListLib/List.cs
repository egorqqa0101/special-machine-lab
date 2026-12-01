using System;
using System.Collections;
using System.Collections.Generic;

namespace ListLib
{
   
    public class ListLib<T> :IEnumerable<T> 
    {
        public int Count { get; private set; }
        Node<T> _head;
        Node<T> _tail;

        public ListLib()
        {
            Count = 0;
        }
       public ListLib(IEnumerable<T> items)
        {
            if (items == null )
            {
                throw new ArgumentNullException();
            }
            foreach (var item in items)
            {
                Add(item);
            }

        }
        public void Add(T value)
        {
            var node = new Node<T>(value);
            if (_head == null)
            {
                _head = node;
            }
            else 
            {
                _tail.Next = node;
            }
            _tail = node;
            Count++;
        }

        
        public IEnumerator<T> GetEnumerator()
        {
            for (var current = _head; current != null; current = current.Next)
            {
                yield return current.Value;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            for (var current = _head; current != null; current = current.Next)
            {
                yield return current.Value;
            }
        }

        public void Sort(IComparer<T> comparer)
        {
            if (comparer == null)
            {
                throw new ArgumentNullException(nameof(comparer));
            }

            if (_head == null || _head.Next == null)
            {
                return;
            }

            var dummy = new Node<T>(default(T)) { Next = _head };
            bool swapped;
            do
            {
                swapped = false;
                var prev = dummy;
                var curr = dummy.Next;

                while (curr != null && curr.Next != null)
                {
                    if (comparer.Compare(curr.Value, curr.Next.Value) > 0)
                    {
                        var next = curr.Next;
                        curr.Next = next.Next;
                        next.Next = curr;
                        prev.Next = next;

                        prev = next;
                        swapped = true;
                    }
                    else
                    {
                        prev = curr;
                        curr = curr.Next;
                    }
                }
            } while (swapped);

            _head = dummy.Next;
            var tail = _head;
            while (tail.Next != null)
            {
                tail = tail.Next;
            }
            _tail = tail;
        }
    }
}
