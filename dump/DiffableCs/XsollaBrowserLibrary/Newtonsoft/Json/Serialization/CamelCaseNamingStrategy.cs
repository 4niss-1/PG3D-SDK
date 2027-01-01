namespace Newtonsoft.Json.Serialization;

internal class CamelCaseNamingStrategy : NamingStrategy
{

	public CamelCaseNamingStrategy() { }

	[NullableContext(1)]
	protected override string ResolvePropertyName(string name) { }

}
