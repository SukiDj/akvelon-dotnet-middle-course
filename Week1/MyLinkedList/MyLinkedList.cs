using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyLinkedList
{
    public class MyLinkedList<T> : IEnumerable<T>
    {
        private Node<T>? _head;
        private Node<T>? _tail;
        public int Count { get; private set; }
        public void AddFirst(T value)
        {
            Node<T> newNode = new Node<T>(value);
            if (_head == null)
            {
                _head = newNode;
                _tail = newNode;
            }
            else
            {
                newNode.Next = _head;
                _head = newNode;
            }
            Count++;
        }
        public void AddLast(T value)
        {
            Node<T> newNode = new Node<T>(value);
            if (_tail == null)
            {
                _head = newNode;
                _tail = newNode;
            }
            else
            {
                _tail.Next = newNode;
                _tail = newNode;
            }
            Count++;
        }
        public T RemoveFirst()
        {
            if (_head == null)
            {
                throw new InvalidOperationException("The list is empty.");
            }
            T value = _head.Value;
            _head = _head.Next;
            if (_head == null)
            {
                _tail = null;
            }
            Count--;
            return value;
        }
        public bool Remove(T value)
        {
            Node<T>? current = _head;
            Node<T>? previous = null;
            while (current != null)
            {
                if (EqualityComparer<T>.Default.Equals(current.Value, value))
                {
                    if (previous == null)
                        _head = current.Next;
                    else
                        previous.Next = current.Next;
                    if (current == _tail)
                        _tail = previous;
                    Count--;
                    return true;
                }
                previous = current;
                current = current.Next;
            }
            return false;
        }
        public bool Contains(T value)
        {
            Node<T>? current = _head;
            while (current != null)
            {
                if (EqualityComparer<T>.Default.Equals(current.Value, value))
                {
                    return true;
                }
                current = current.Next;
            }
            return false;
        }
        public void Clear()
        {
            _head = null;
            _tail = null;
            Count = 0;
        }
        public IEnumerator<T> GetEnumerator()
        {
            Node<T>? current = _head;
            while (current != null)
            {
                yield return current.Value;
                current = current.Next;
            }
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}