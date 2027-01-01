namespace Newtonsoft.Json.Linq;

public class JTokenEqualityComparer : IEqualityComparer<JToken>
{

	public JTokenEqualityComparer() { }

	[NullableContext(2)]
	public bool Equals(JToken x, JToken y) { }

	[NullableContext(1)]
	public int GetHashCode(JToken obj) { }

}
