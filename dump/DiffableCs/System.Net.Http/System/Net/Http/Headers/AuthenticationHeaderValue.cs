namespace System.Net.Http.Headers;

public class AuthenticationHeaderValue : ICloneable
{
	[CompilerGenerated]
	private string <Parameter>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Scheme>k__BackingField; //Field offset: 0x18

	public string Parameter
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public string Scheme
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private AuthenticationHeaderValue() { }

	public override bool Equals(object obj) { }

	[CompilerGenerated]
	public string get_Parameter() { }

	[CompilerGenerated]
	public string get_Scheme() { }

	public override int GetHashCode() { }

	[CompilerGenerated]
	private void set_Parameter(string value) { }

	[CompilerGenerated]
	private void set_Scheme(string value) { }

	private object System.ICloneable.Clone() { }

	public override string ToString() { }

	public static bool TryParse(string input, out AuthenticationHeaderValue parsedValue) { }

	internal static bool TryParse(string input, int minimalCount, out List<AuthenticationHeaderValue> result) { }

	private static bool TryParseElement(Lexer lexer, out AuthenticationHeaderValue parsedValue, out Token t) { }

}
