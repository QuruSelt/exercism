using System.Collections;

public abstract class GraphElement : IEnumerable<Attr> {
    public HashSet<Attr> Attrs { get; } = new();
    
    public void Add(String key, String word) => Attrs.Add(new Attr(key, word));
    IEnumerator<Attr> IEnumerable<Attr>.GetEnumerator() => Attrs.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => Attrs.GetEnumerator();

    public int AttrHash() => HashSet<Attr>.CreateSetComparer().GetHashCode(Attrs);
}

public class Node : GraphElement, IEquatable<Node>
{
    public String Name;
    
    public Node(String name) {
        Name = name;
    }

    public override int GetHashCode() => HashCode.Combine(Name,  AttrHash());
    public override bool Equals(object? obj) => Equals(obj as Node);
    public bool Equals(Node? other) => other is not null && Name == other.Name && Attrs.SetEquals(other.Attrs);
    
    public static bool operator ==(Node a, Node b) => a.Equals(b);
    public static bool operator !=(Node a, Node b) => !(a.Equals(b));
}

public class Edge : GraphElement, IEquatable<Edge>
{
    public String NodeA;
    public String NodeB;

    public Edge(String nodeA, String nodeB) {
        NodeA = nodeA;
        NodeB = nodeB;
    }

    public override int GetHashCode() => HashCode.Combine(NodeA, NodeB, AttrHash());
    public override bool Equals(object? obj) => Equals(obj as Edge);
    public bool Equals(Edge? other) => other is not null && NodeA == other.NodeA && NodeB == other.NodeB && Attrs.SetEquals(other.Attrs);
    
    public static bool operator ==(Edge a, Edge b) => a.Equals(b);
    public static bool operator !=(Edge a, Edge b) => !(a.Equals(b));
}

public class Attr : IEquatable<Attr>
{
    public String Key;
    public String Word;
    
    public Attr(String key, String word) {
        Key = key;
        Word = word;
    }

    public override int GetHashCode() => HashCode.Combine(Key, Word);
    public bool Equals(Attr other) => Key == other.Key && Word == other.Word;
    public static bool operator ==(Attr a, Attr b) => a.Equals(b);
    public static bool operator !=(Attr a, Attr b) => !(a.Equals(b));
}

public class Graph : IEnumerable<Node>, IEnumerable<Edge>, IEnumerable<Attr>
{
    public HashSet<Node> Nodes;
    public List<Edge> Edges;
    public HashSet<Attr> Attrs;

    public Graph() {
        Nodes = new HashSet<Node>();
        Edges = new List<Edge>();
        Attrs = new HashSet<Attr>();
    }

    public void Add(Node node) => Nodes.Add(node);
    public void Add(Edge edge) => Edges.Add(edge);
    public void Add(String key, String word) => Attrs.Add(new Attr(key, word));

    IEnumerator<Node> IEnumerable<Node>.GetEnumerator() => Nodes.GetEnumerator();
    IEnumerator<Edge> IEnumerable<Edge>.GetEnumerator() => Edges.GetEnumerator();
    IEnumerator<Attr> IEnumerable<Attr>.GetEnumerator() => Attrs.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => Nodes.GetEnumerator();
}