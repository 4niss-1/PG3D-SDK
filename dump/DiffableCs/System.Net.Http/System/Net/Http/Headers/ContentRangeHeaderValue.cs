namespace System.Net.Http.Headers;

public class ContentRangeHeaderValue : ICloneable
{
	private string unit; //Field offset: 0x10
	[CompilerGenerated]
	private Nullable<long> <From>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Nullable<long> <Length>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Nullable<long> <To>k__BackingField; //Field offset: 0x38

	public Nullable<long> From
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public Nullable<long> Length
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public Nullable<long> To
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public string Unit
	{
		 get { } //Length: 5
	}

	private ContentRangeHeaderValue() { }

	public override bool Equals(object obj) { }

	[CompilerGenerated]
	public Nullable<long> get_From() { }

	[CompilerGenerated]
	public Nullable<long> get_Length() { }

	[CompilerGenerated]
	public Nullable<long> get_To() { }

	public string get_Unit() { }

	public override int GetHashCode() { }

	[CompilerGenerated]
	private void set_From(Nullable<long> value) { }

	[CompilerGenerated]
	private void set_Length(Nullable<long> value) { }

	[CompilerGenerated]
	private void set_To(Nullable<long> value) { }

	private object System.ICloneable.Clone() { }

	public override string ToString() { }

	public static bool TryParse(string input, out ContentRangeHeaderValue parsedValue) { }

}
