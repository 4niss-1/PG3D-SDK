namespace System.Net.Http.Headers;

public class RangeItemHeaderValue : ICloneable
{
	[CompilerGenerated]
	private Nullable<long> <From>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Nullable<long> <To>k__BackingField; //Field offset: 0x20

	public Nullable<long> From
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

	public RangeItemHeaderValue(Nullable<long> from, Nullable<long> to) { }

	public override bool Equals(object obj) { }

	[CompilerGenerated]
	public Nullable<long> get_From() { }

	[CompilerGenerated]
	public Nullable<long> get_To() { }

	public override int GetHashCode() { }

	[CompilerGenerated]
	private void set_From(Nullable<long> value) { }

	[CompilerGenerated]
	private void set_To(Nullable<long> value) { }

	private object System.ICloneable.Clone() { }

	public override string ToString() { }

}
