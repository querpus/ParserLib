namespace Parser.Ops.Meta;

/// <summary>Use this to mark an operation property to be loaded from XML, that has child elements following this format:
/// <c>&lt;Property name="prop_name" content_var="key_in_data"/></c>
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class OperationListPropertiesAttribute () : Attribute { }

/// <summary>Use this to mark an operation property to be loaded from XML, that has child elements following the rule format.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class OperationRuleComponentAttribute () : Attribute { }
