namespace Parser.Ops;

public record struct ContentProperty (string PropertyName, string? ContentKey = null, string? Content = null) : IEquatable<ContentProperty>, ISerializable
{
  private readonly string SerializedContent => ContentKey is not null ? $"content_var='{ContentKey}'" : $"content='{Content}'";
  public readonly bool Equals (ContentProperty property) => PropertyName == property.PropertyName && ContentKey == property.ContentKey && Content == property.Content;
  public override readonly int GetHashCode () => HashCode.Combine(PropertyName, ContentKey, Content);
  public readonly string Serialize () => $"<Property name='{PropertyName}' {SerializedContent} />";
}
