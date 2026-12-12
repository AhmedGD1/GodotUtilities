using Godot;

namespace GodotUtilities;

public static class NodeExtension
{
    extension(Node node)
    {
        public bool HasNode<T>() => node.HasNode(typeof(T).Name);

        public void AddToGroup() => node.AddToGroup(node.GetType().Name);

        public void AddChildDeferred(Node child) => node.CallDeferred(Node.MethodName.AddChild, child);

        public void QueueFreeChildren()
        {
            foreach (var child in node.GetChildren())
                child.QueueFree();
        }
        
        public void RemoveAndQueueFreeChildren()
        {
            foreach (var child in node.GetChildren())
            {
                if (child is Node childNode)
                {
                    node.RemoveChild(childNode);
                    childNode.QueueFree();
                }
            }
        }
        
        public T GetNode<T>() where T : Node => node.GetNode<T>(typeof(T).Name);
    
        public T GetNodeOrNull<T>() where T : Node => node.GetNodeOrNull<T>(typeof(T).Name);
    
        public T GetAutoload<T>() where T : Node => node.GetNode<T>($"/root/{typeof(T).Name}");
    
        public T GetSibling<T>(int index) where T : Node => (T)node.GetParent().GetChild(index);

        public T GetLastChild<T>() where T : Node => node.GetChildCount() > 0 ? node.GetChild<T>(node.GetChildCount() - 1) : null;
        
        public Node GetLastChild() => node.GetChildCount() > 0 ? node.GetChild(node.GetChildCount() - 1) : null;
        
        public IEnumerable<T> GetChildrenOfType<T>() where T : Node => node.GetChildren().OfType<T>();
    
        public T GetChildOfType<T>(bool recursive = false) where T : Node => node.TryGetChildOfType<T>(out var result, recursive) ? result : null;

        public bool TryGetChildOfType<T>(out T result, bool recursive = false) where T : Node
        {
            foreach (var child in node.GetChildren())
            {
                if (child is T t)
                {
                    result = t;
                    return true;
                }
    
                if (recursive && child.TryGetChildOfType(out result, recursive: true))
                    return true;
            }
    
            result = default;
            return false;
        }
    
        public List<Node> GetDescendants()
        {
            var result = new List<Node>();
    
            foreach (var child in node.GetChildren())
            {
                result.AddRange(child.GetDescendants());
                result.Add(child);
            }
    
            return result;
        }
    }
}
