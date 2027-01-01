namespace System.Net.Http.Headers;

public class RetryConditionHeaderValue : ICloneable
{
	[CompilerGenerated]
	private Nullable<DateTimeOffset> <Date>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Nullable<TimeSpan> <Delta>k__BackingField; //Field offset: 0x28

	public Nullable<DateTimeOffset> Date
	{
		[CompilerGenerated]
		 get { } //Length: 21
		[CompilerGenerated]
		private set { } //Length: 18
	}

	public Nullable<TimeSpan> Delta
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public RetryConditionHeaderValue(DateTimeOffset date) { }

	public RetryConditionHeaderValue(TimeSpan delta) { }

	public override bool Equals(object obj) { }

	[CompilerGenerated]
	public Nullable<DateTimeOffset> get_Date() { }

	[CompilerGenerated]
	public Nullable<TimeSpan> get_Delta() { }

	public override int GetHashCode() { }

	[CompilerGenerated]
	private void set_Date(Nullable<DateTimeOffset> value) { }

	[CompilerGenerated]
	private void set_Delta(Nullable<TimeSpan> value) { }

	private object System.ICloneable.Clone() { }

	public override string ToString() { }

	public static bool TryParse(string input, out RetryConditionHeaderValue parsedValue) { }

}
