using System.Collections;

public class Utils<T> {
    public static int SetToCode(HashSet<T> s) {
        int setHash = 0;
        foreach (T i in s)
            setHash ^= i.GetHashCode();

        return setHash;
    }
}

public class Node : IEquatable<Node>, IEnumerable<Attr>
{
    public String Name;
    public HashSet<Attr> Attrs;
    
    public Node(String name) {
        Name = name;
        Attrs = new HashSet<Attr>();
    }

    public void Add(String key, String word) => Attrs.Add(new Attr(key, word));
    IEnumerator<Attr> IEnumerable<Attr>.GetEnumerator() => Attrs.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => Attrs.GetEnumerator();

    public override int GetHashCode() => HashCode.Combine(Name, Utils<Attr>.SetToCode(Attrs));
    public bool Equals(Node other) => Name == other.Name && Attrs.SetEquals(other.Attrs);
    public static bool operator ==(Node a, Node b) => a.Equals(b);
    public static bool operator !=(Node a, Node b) => !(a.Equals(b));
}

public class Edge : IEquatable<Edge>, IEnumerable<Attr>
{
    public String NodeA;
    public String NodeB;
    public HashSet<Attr> Attrs;

    public Edge(String nodeA, String nodeB) {
        NodeA = nodeA;
        NodeB = nodeB;
        Attrs = new HashSet<Attr>();
    }
    
    public void Add(String key, String word) => Attrs.Add(new Attr(key, word));
    IEnumerator<Attr> IEnumerable<Attr>.GetEnumerator() => Attrs.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => Attrs.GetEnumerator();

    public override int GetHashCode() => HashCode.Combine(NodeA, NodeB, Utils<Attr>.SetToCode(Attrs));
    public bool Equals(Edge other) => NodeA == other.NodeA && NodeB == other.NodeB && Attrs.SetEquals(other.Attrs);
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
    public HashSet<Edge> Edges;
    public HashSet<Attr> Attrs;

    public Graph() {
        Nodes = new HashSet<Node>();
        Edges = new HashSet<Edge>();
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