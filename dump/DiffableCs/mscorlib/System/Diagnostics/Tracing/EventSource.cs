namespace System.Diagnostics.Tracing;

public class EventSource : IDisposable
{
	protected internal struct EventData
	{
		[CompilerGenerated]
		private nint <DataPointer>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private int <Size>k__BackingField; //Field offset: 0x8
		[CompilerGenerated]
		private int <Reserved>k__BackingField; //Field offset: 0xC

		public nint DataPointer
		{
			[CompilerGenerated]
			 set { } //Length: 4
		}

		internal int Reserved
		{
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public int Size
		{
			[CompilerGenerated]
			 set { } //Length: 4
		}

		[CompilerGenerated]
		public void set_DataPointer(nint value) { }

		[CompilerGenerated]
		internal void set_Reserved(int value) { }

		[CompilerGenerated]
		public void set_Size(int value) { }

	}

	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x10

	private string Name
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	protected EventSource() { }

	public EventSource(string eventSourceName) { }

	internal EventSource(Guid eventSourceGuid, string eventSourceName) { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	protected override void Finalize() { }

	public bool IsEnabled() { }

	public bool IsEnabled(EventLevel level, EventKeywords keywords) { }

	[CompilerGenerated]
	private void set_Name(string value) { }

	protected void WriteEvent(int eventId, object[] args) { }

	protected void WriteEvent(int eventId, long arg1, string arg2) { }

	protected void WriteEvent(int eventId, long arg1) { }

	protected void WriteEvent(int eventId, int arg1, int arg2, int arg3) { }

	protected void WriteEvent(int eventId) { }

	protected void WriteEvent(int eventId, string arg1) { }

	protected void WriteEvent(int eventId, int arg1) { }

	protected void WriteEvent(int eventId, string arg1, string arg2, string arg3) { }

	protected void WriteEvent(int eventId, int arg1, int arg2) { }

	[CLSCompliant(False)]
	protected void WriteEventCore(int eventId, int eventDataCount, EventData* data) { }

}
