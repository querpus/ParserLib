namespace Parser.Ops;

public record struct ContentProperty (string PropertyName, string? ContentKey = null, string? Content = null) : IEquatable<ContentProperty>
{
  public readonly bool Equals (ContentProperty property) => PropertyName == property.PropertyName && ContentKey == property.ContentKey && Content == property.Content;
  public override readonly int GetHashCode () => HashCode.Combine(PropertyName, ContentKey, Content);
}
