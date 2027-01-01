namespace System.Net.Http.Headers;

public class ProductHeaderValue : ICloneable
{
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Version>k__BackingField; //Field offset: 0x18

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public string Version
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	internal ProductHeaderValue() { }

	public override bool Equals(object obj) { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public string get_Version() { }

	public override int GetHashCode() { }

	[CompilerGenerated]
	internal void set_Name(string value) { }

	[CompilerGenerated]
	internal void set_Version(string value) { }

	private object System.ICloneable.Clone() { }

	public override string ToString() { }

	internal static bool TryParse(string input, int minimalCount, out List<ProductHeaderValue> result) { }

	private static bool TryParseElement(Lexer lexer, out ProductHeaderValue parsedValue, out Token t) { }

}
