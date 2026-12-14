namespace Parser.Ops;

/// <summary>Use this to mark an operation property to be loaded from XML, that has child elements.</summary>
/// <param name="generateType">The <see cref="Type"/> they should generate.</param>
[AttributeUsage(AttributeTargets.Property)]
public sealed class OperationListPropertiesAttribute () : Attribute { }
