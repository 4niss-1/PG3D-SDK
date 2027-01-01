namespace Facebook.Unity;

internal class MethodArguments
{
	private IDictionary<string, object> arguments; //Field offset: 0x10

	public MethodArguments() { }

	public MethodArguments(MethodArguments methodArgs) { }

	private MethodArguments(IDictionary<string, object> arguments) { }

	public void AddCommaSeparatedList(string argumentName, IEnumerable<string> value) { }

	public void AddDictionary(string argumentName, IDictionary<string, object> dict) { }

	public void AddList(string argumentName, IEnumerable<T> list) { }

	public void AddNullablePrimitive(string argumentName, Nullable<T> nullable) { }

	public void AddPrimative(string argumentName, T value) { }

	public void AddString(string argumentName, string value) { }

	public void AddUri(string argumentName, Uri uri) { }

	public string ToJsonString() { }

	private static Dictionary<string, string> ToStringDict(IDictionary<string, object> dict) { }

}
