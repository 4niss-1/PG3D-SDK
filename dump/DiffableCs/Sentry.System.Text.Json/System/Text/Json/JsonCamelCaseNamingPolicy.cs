namespace System.Text.Json;

internal sealed class JsonCamelCaseNamingPolicy : JsonNamingPolicy
{

	public JsonCamelCaseNamingPolicy() { }

	public override string ConvertName(string name) { }

	private static void FixCasing(Span<char> chars) { }

}
