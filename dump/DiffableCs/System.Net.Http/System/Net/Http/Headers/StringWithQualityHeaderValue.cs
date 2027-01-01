namespace System.Net.Http.Headers;

public class StringWithQualityHeaderValue : ICloneable
{
	[CompilerGenerated]
	private Nullable<double> <Quality>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Value>k__BackingField; //Field offset: 0x20

	public Nullable<double> Quality
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public string Value
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private StringWithQualityHeaderValue() { }

	public override bool Equals(object obj) { }

	[CompilerGenerated]
	public Nullable<double> get_Quality() { }

	[CompilerGenerated]
	public string get_Value() { }

	public override int GetHashCode() { }

	[CompilerGenerated]
	private void set_Quality(Nullable<double> value) { }

	[CompilerGenerated]
	private void set_Value(string value) { }

	private object System.ICloneable.Clone() { }

	public override string ToString() { }

	internal static bool TryParse(string input, int minimalCount, out List<StringWithQualityHeaderValue> result) { }

	private static bool TryParseElement(Lexer lexer, out StringWithQualityHeaderValue parsedValue, out Token t) { }

}
