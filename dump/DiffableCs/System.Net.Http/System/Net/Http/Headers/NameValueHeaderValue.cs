namespace System.Net.Http.Headers;

public class NameValueHeaderValue : ICloneable
{
	internal string value; //Field offset: 0x10
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x18

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public string Value
	{
		 get { } //Length: 5
		 set { } //Length: 453
	}

	public NameValueHeaderValue(string name, string value) { }

	protected internal NameValueHeaderValue(NameValueHeaderValue source) { }

	internal NameValueHeaderValue() { }

	internal static NameValueHeaderValue Create(string name, string value) { }

	public override bool Equals(object obj) { }

	[CompilerGenerated]
	public string get_Name() { }

	public string get_Value() { }

	public override int GetHashCode() { }

	[CompilerGenerated]
	internal void set_Name(string value) { }

	public void set_Value(string value) { }

	private object System.ICloneable.Clone() { }

	public override string ToString() { }

	private static bool TryParseElement(Lexer lexer, out NameValueHeaderValue parsedValue, out Token t) { }

	internal static bool TryParseParameters(Lexer lexer, out List<NameValueHeaderValue> result, out Token t) { }

	internal static bool TryParsePragma(string input, int minimalCount, out List<NameValueHeaderValue> result) { }

}
