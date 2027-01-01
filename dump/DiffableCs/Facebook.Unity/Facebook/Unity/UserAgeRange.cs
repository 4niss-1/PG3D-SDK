namespace Facebook.Unity;

public class UserAgeRange
{
	[CompilerGenerated]
	private long <Min>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private long <Max>k__BackingField; //Field offset: 0x18

	public long Max
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public long Min
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	internal UserAgeRange(long min, long max) { }

	internal static UserAgeRange AgeRangeFromDictionary(IDictionary<string, string> dictionary) { }

	[CompilerGenerated]
	public long get_Max() { }

	[CompilerGenerated]
	public long get_Min() { }

	[CompilerGenerated]
	private void set_Max(long value) { }

	[CompilerGenerated]
	private void set_Min(long value) { }

	public override string ToString() { }

}
