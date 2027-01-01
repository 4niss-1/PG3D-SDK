namespace System.IO.MemoryMappedFiles;

internal class MemoryMappedView : IDisposable
{
	private SafeMemoryMappedViewHandle m_viewHandle; //Field offset: 0x10
	private long m_pointerOffset; //Field offset: 0x18
	private long m_size; //Field offset: 0x20
	private MemoryMappedFileAccess m_access; //Field offset: 0x28

	internal MemoryMappedFileAccess Access
	{
		 get { } //Length: 4
	}

	internal bool IsClosed
	{
		 get { } //Length: 21
	}

	internal long PointerOffset
	{
		 get { } //Length: 5
	}

	internal long Size
	{
		 get { } //Length: 5
	}

	internal SafeMemoryMappedViewHandle ViewHandle
	{
		 get { } //Length: 5
	}

	private MemoryMappedView(SafeMemoryMappedViewHandle viewHandle, long pointerOffset, long size, MemoryMappedFileAccess access) { }

	internal static MemoryMappedView Create(nint handle, long offset, long size, MemoryMappedFileAccess access) { }

	protected virtual void Dispose(bool disposing) { }

	public void Dispose() { }

	public void Flush(nint capacity) { }

	internal MemoryMappedFileAccess get_Access() { }

	internal bool get_IsClosed() { }

	internal long get_PointerOffset() { }

	internal long get_Size() { }

	internal SafeMemoryMappedViewHandle get_ViewHandle() { }

}
