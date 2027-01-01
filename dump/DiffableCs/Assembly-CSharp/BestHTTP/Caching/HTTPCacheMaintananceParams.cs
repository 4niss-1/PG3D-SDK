namespace BestHTTP.Caching;

public sealed class HTTPCacheMaintananceParams
{
	[CompilerGenerated]
	private TimeSpan <DeleteOlder>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ulong <MaxCacheSize>k__BackingField; //Field offset: 0x18

	public TimeSpan DeleteOlder
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public ulong MaxCacheSize
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public HTTPCacheMaintananceParams(TimeSpan deleteOlder, ulong maxCacheSize) { }

	[CompilerGenerated]
	public TimeSpan get_DeleteOlder() { }

	[CompilerGenerated]
	public ulong get_MaxCacheSize() { }

	[CompilerGenerated]
	private void set_DeleteOlder(TimeSpan value) { }

	[CompilerGenerated]
	private void set_MaxCacheSize(ulong value) { }

}
