namespace Sentry;

[Nullable(0)]
[NullableContext(2)]
public class SentrySession : ISentrySession
{
	[CompilerGenerated]
	private readonly SentryId <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <DistinctId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly DateTimeOffset <StartTimestamp>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[Nullable(1)]
	private readonly string <Release>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly string <Environment>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly string <IpAddress>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly string <UserAgent>k__BackingField; //Field offset: 0x50
	private int _errorCount; //Field offset: 0x58
	private int _sequenceNumber; //Field offset: 0x5C
	private InterlockedBoolean _isMarkedAsPendingUnhandled; //Field offset: 0x60

	public string DistinctId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string Environment
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int ErrorCount
	{
		 get { } //Length: 4
	}

	public SentryId Id
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public string IpAddress
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal bool IsMarkedAsPendingUnhandled
	{
		 get { } //Length: 25
	}

	[Nullable(1)]
	public string Release
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 5
	}

	public DateTimeOffset StartTimestamp
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public string UserAgent
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal SentrySession(SentryId id, string distinctId, DateTimeOffset startTimestamp, string release, string environment, string ipAddress, string userAgent) { }

	public SentrySession(string distinctId, string release, string environment) { }

	[NullableContext(1)]
	internal SessionUpdate CreateUpdate(bool isInitial, DateTimeOffset timestamp, Nullable<SessionEndStatus> endStatus = null) { }

	[CompilerGenerated]
	public string get_DistinctId() { }

	[CompilerGenerated]
	public string get_Environment() { }

	public int get_ErrorCount() { }

	[CompilerGenerated]
	public SentryId get_Id() { }

	[CompilerGenerated]
	public string get_IpAddress() { }

	internal bool get_IsMarkedAsPendingUnhandled() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public string get_Release() { }

	[CompilerGenerated]
	public DateTimeOffset get_StartTimestamp() { }

	[CompilerGenerated]
	public string get_UserAgent() { }

	internal void MarkUnhandledException() { }

	public void ReportError() { }

}
