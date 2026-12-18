//#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Common;

/// <summary>This can represent a single object, no objects, or multiple objects.</summary>
/// <typeparam name="T">The type of object.</typeparam>
public class OneOrMany<T> () : IOneOrMany<T> where T : notnull
{
  public OneOrMany (T single) : this() => Value = single;
  public OneOrMany (IEnumerable<T> multiple) : this() => Values = [.. multiple];
  protected Collection<T> Items { get; } = [];
  public T? Value
  {
    get => Items.Count != 1 ? default : Items[0];
    set
    {
      Items.Clear();
      if (value is not null)
        Items.Add(value);
    }
  }

  public IEnumerable<T> Values
  {
    get => Items;
    set
    {
      Items.Clear();
      Items.AddRange(value);
    }
  }

  public int Count => Items.Count;
  public bool IsSingle => Count == 1;
  public bool IsEmpty => Count == 0;
  public bool IsMany => Count > 1;

  public void Add (T item) => Items.Add(item);
  public void Add (IEnumerable<T> items) => Items.AddRange(items);

  public static implicit operator T? (OneOrMany<T> combo) => combo.Value;
  public static implicit operator ImmutableList<T>? (OneOrMany<T> combo) => [.. combo.Values];

  public static implicit operator OneOrMany<T> (T single) => new(single);
  public static implicit operator OneOrMany<T> (Collection<T> many) => new(many);
  public static implicit operator OneOrMany<T> (T[] many) => new(many);
}

