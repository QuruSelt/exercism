using System.Collections;
using System.Collections.Generic;

public class SimpleLinkedList<T> : IEnumerable<T>
{
    private class Link<T> {
        private T _val;
        private Link<T>? _next;

        public Link(T value) {
            _val = value;
            _next = null;
        }

        public T Value => _val;
        public Link<T> Next => _next;

        public void SetNext(Link<T> next) => _next = next;
        public void NoNext() => _next = null;
    }

    private int _count;
    private Link<T>? _head;
    
    public int Count => _count;

    public SimpleLinkedList(params T[] values) {
        _count = 0;
        _head = null;
        foreach (T v in values) {
            Push(v);
        }
    }
    
    public void Push(T value)
    {
        Link<T> newHead = new Link<T>(value);
        newHead.SetNext(_head);
        _head = newHead;
        
        _count++;

        return;
    }

    public T Pop()
    {
        if (_head is null) return default(T);
        T val = _head.Value;
        _head = _head.Next;
        
        _count--;

        return val;
    }

    // IEnumerable<T>
    public void Add(T value) => Push(value);

    public IEnumerator<T> GetEnumerator() {
        for (var item = _head; item is not null; item = item.Next)
            yield return item.Value;
    }
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();}