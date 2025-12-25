using Ujhhgtg.Library.ExtensionMethods;

namespace Ujhhgtg.Library;

public readonly struct PathObject(string s) : IEquatable<PathObject>, IEquatable<string>
{
    private readonly string _path = s;

    public string FullPath => Path.GetFullPath(_path);
    public bool Exists => File.Exists(FullPath);
    public bool IsFile => File.Exists(FullPath);
    public bool IsDirectory => Directory.Exists(FullPath);

    public static implicit operator string(PathObject p) => p.ToString();
    public static implicit operator PathObject(string s) => new(s);

    public static PathObject operator +(PathObject p1, PathObject p2)
    {
        return p1 / p2;
    }

    public static PathObject operator /(PathObject p1, PathObject p2)
    {
        return Path.Combine(p1._path, p2._path);
    }

    public bool Equals(PathObject other)
    {
        return FullPath == other.FullPath;
    }

    public bool Equals(string? other)
    {
        if (other is null) return false;

        return FullPath == other.AsPath().FullPath;
    }

    public override bool Equals(object? obj)
    {
        return obj is PathObject other && Equals(other);
    }

    public override int GetHashCode()
    {
        return _path.GetHashCode();
    }

    public override string ToString()
    {
        return _path;
    }

    public static bool operator ==(PathObject p1, PathObject p2)
    {
        return p1.Equals(p2);
    }

    public static bool operator !=(PathObject p1, PathObject p2)
    {
        return !(p1 == p2);
    }
}
