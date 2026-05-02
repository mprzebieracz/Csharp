namespace Tree;
 
class Tree {
    public static IEnumerable<T> Traverse<T>(T root) where T: INode<T> {
        yield return root;
        var stack = new Stack<IEnumerator<T>>();
        stack.Push(root.Children.GetEnumerator());
        try {
            while (stack.Count > 0) {
                var child = stack.Peek();
                if (child.MoveNext()) {
                    yield return child.Current;
                    stack.Push(child.Current.Children.GetEnumerator());
                }
                else {
                    stack.Pop().Dispose();
                }
            }
        }
        finally {
            while (stack.Count > 0) {
                stack.Pop().Dispose();
            }
        }
    }
}