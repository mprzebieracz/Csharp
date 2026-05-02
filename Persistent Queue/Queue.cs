namespace Queue;
 
class Queue {
    public static IQueue<T> EmptyQueue<T>() {
        return new PersistentFingerTree0<T>();
    }
}
 
class Node<T>
{
    public T first { get; }
    public T? second { get; }
    bool full;
 
    public Node(T first, T second) {
        this.first = first;
        this.second = second;
        full = true;
    }
 
    public Node(T first) {
        this.first = first;
        this.second = default;
        full = false;
    }
 
    public int Count => full ? 2 : 1;
 
    public T Front => first;
 
    public Node<T> Add(T value) {
        if (!full) {
            return new Node<T>(first, value);
        }
        else {
            throw new InvalidOperationException();
        }
    }
 
    public Node<T> Pop() {
        if (!full) {
            throw new InvalidOperationException();
        }
        return new Node<T>(second!);
    }
}
 
interface IFingerTree<T> : IQueue<T> {
    // int Size { get; }
}
 
class PersistentFingerTree<T> : IFingerTree<T> {
    readonly Node<T> front;
    readonly Node<T> back;
    readonly IFingerTree<Node<T>> middle;
 
    // public int Size => front.Count + middle.Size + back.Count;
 
    public bool IsEmpty => false;
 
    public PersistentFingerTree(Node<T> front, IFingerTree<Node<T>> middle, Node<T> back) {
        this.front = front;
        this.middle = middle;
        this.back = back;
    }
 
    public T Front => front.Front;
 
    public IFingerTree<T> Pop() {
        if (front.Count == 2) {
            return new PersistentFingerTree<T>(front.Pop(), middle, back);
        }
        else {
            if (middle.IsEmpty) {
                if (back.Count == 2) {
                    return new PersistentFingerTree2<T>(back.first, back.second!);
                }
                else {
                    return new PersistentFingerTree1<T>(back.first);
                }
            }
            else {
                Node<T> newFront = middle.Front;
                return new PersistentFingerTree<T>(newFront, (IFingerTree<Node<T>>) middle.Pop(), back);
            }
        }
    }
 
    public IFingerTree<T> Push(T elem) {
        if (back.Count == 1) {
            return new PersistentFingerTree<T>(front, middle, back.Add(elem));
        }
        else {
            return new PersistentFingerTree<T>(front, (IFingerTree<Node<T>>) middle.Push(back), new Node<T>(elem));
        }
    }
 
    IQueue<T> IQueue<T>.Pop() => Pop();
 
    IQueue<T> IQueue<T>.Push(T elem) => Push(elem);
}
 
 
class PersistentFingerTree0<T> : IFingerTree<T> {
    public bool IsEmpty => true;
 
    public T Front => throw new InvalidOperationException();
 
    public IFingerTree<T> Pop() => throw new InvalidOperationException();
 
    public IFingerTree<T> Push(T elem) => new PersistentFingerTree1<T>(elem);
 
    // public int Size => 0;
 
    IQueue<T> IQueue<T>.Pop() => Pop();
 
    IQueue<T> IQueue<T>.Push(T elem) => Push(elem);
}
 
class PersistentFingerTree1<T> : IFingerTree<T> {
    readonly T elem;
 
    public PersistentFingerTree1(T elem) {
        this.elem = elem;
    }
 
    public bool IsEmpty => false;
 
    public T Front => elem;
 
    public IFingerTree<T> Pop() => new PersistentFingerTree0<T>();
 
    public IFingerTree<T> Push(T elem) => new PersistentFingerTree2<T>(this.elem, elem);
 
    // public int Size => 1;
 
    IQueue<T> IQueue<T>.Pop() => Pop();
 
    IQueue<T> IQueue<T>.Push(T elem) => Push(elem);
}
 
 
class PersistentFingerTree2<T> : IFingerTree<T> {
 
    readonly T first;
    readonly T second;
 
    public PersistentFingerTree2(T first, T second) {
        this.first = first;
        this.second = second;
    }
 
    public bool IsEmpty => false;
 
    public T Front => first;
 
    public IFingerTree<T> Pop() => new PersistentFingerTree1<T>(second);
 
    public IFingerTree<T> Push(T elem) => new PersistentFingerTree<T>(new Node<T>(first, second), new PersistentFingerTree0<Node<T>>(), new Node<T>(elem));
 
    // public int Size => 2;
 
    IQueue<T> IQueue<T>.Pop() => Pop();
 
    IQueue<T> IQueue<T>.Push(T elem) => Push(elem);
}