public class FacialFeatures : IEquatable<FacialFeatures>
{
    public string EyeColor { get; }
    public decimal PhiltrumWidth { get; }

    public FacialFeatures(string eyeColor, decimal philtrumWidth)
    {
        EyeColor = eyeColor;
        PhiltrumWidth = philtrumWidth;
    }

    public override int GetHashCode() => HashCode.Combine(EyeColor, PhiltrumWidth);

    public bool Equals(FacialFeatures? otherFace) => EyeColor == otherFace.EyeColor && PhiltrumWidth == otherFace.PhiltrumWidth;

    public static bool operator ==(FacialFeatures faceA, FacialFeatures faceB) => faceA.Equals(faceB);
    public static bool operator !=(FacialFeatures faceA, FacialFeatures faceB) => !(faceA == faceB);
}

public class Identity : IEquatable<Identity>
{
    public string Email { get; }
    public FacialFeatures FacialFeatures { get; }

    public Identity(string email, FacialFeatures facialFeatures)
    {
        Email = email;
        FacialFeatures = facialFeatures;
    }
    
    public override int GetHashCode() => HashCode.Combine(Email, FacialFeatures);

    public bool Equals(Identity? identity) => Email == identity.Email && FacialFeatures.Equals(identity.FacialFeatures);

    public static bool operator ==(Identity idA, Identity idB) => idA.Equals(idB);
    public static bool operator !=(Identity idA, Identity idB) => !(idA == idB);
}

public class Authenticator
{
    private HashSet<Identity> RegisteredIdentities = new HashSet<Identity>();

    public static bool AreSameFace(FacialFeatures faceA, FacialFeatures faceB) => faceA == faceB;

    public bool IsAdmin(Identity identity) => identity == new Identity("admin@exerc.ism", new FacialFeatures("green", 0.9m));

    public bool Register(Identity identity) => RegisteredIdentities.Add(identity);

    public bool IsRegistered(Identity identity) => RegisteredIdentities.Contains(identity);

    public static bool AreSameObject(Identity identityA, Identity identityB) => object.ReferenceEquals(identityA, identityB);
}
