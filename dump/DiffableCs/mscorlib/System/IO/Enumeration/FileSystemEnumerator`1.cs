namespace System.IO.Enumeration;

public abstract class FileSystemEnumerator`1 : CriticalFinalizerObject, IEnumerator<TResult>, IDisposable, IEnumerator
{
	private readonly string _originalRootDirectory; //Field offset: 0x0
	private readonly string _rootDirectory; //Field offset: 0x0
	private readonly EnumerationOptions _options; //Field offset: 0x0
	private readonly object _lock; //Field offset: 0x0
	private FILE_FULL_DIR_INFORMATION* _entry; //Field offset: 0x0
	private TResult _current; //Field offset: 0x0
	private nint _buffer; //Field offset: 0x0
	private int _bufferLength; //Field offset: 0x0
	private nint _directoryHandle; //Field offset: 0x0
	private string _currentPath; //Field offset: 0x0
	private bool _lastEntryFound; //Field offset: 0x0
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Handle", "Path"})]
	private Queue<ValueTuple<nint, string>> _pending; //Field offset: 0x0

	public TResult Current
	{
		 get { } //Length: 5
	}

	private object System.Collections.IEnumerator.Current
	{
		 get { } //Length: 5
	}

	public FileSystemEnumerator`1(string directory, EnumerationOptions options = null) { }

	private void CloseDirectoryHandle() { }

	private bool ContinueOnDirectoryError(int error, bool ignoreNotFound) { }

	protected virtual bool ContinueOnError(int error) { }

	private nint CreateDirectoryHandle(string path, bool ignoreNotFound = false) { }

	private nint CreateRelativeDirectoryHandle(ReadOnlySpan<char> relativePath, string fullPath) { }

	private nint CreateRelativeDirectoryHandleUWP(ReadOnlySpan<char> relativePath, string fullPath) { }

	private bool DequeueNextDirectory() { }

	private void DirectoryFinished() { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	protected override void Finalize() { }

	private void FindNextEntry() { }

	public TResult get_Current() { }

	private bool GetData() { }

	private bool GetDataUWP() { }

	private void InternalDispose(bool disposing) { }

	public bool MoveNext() { }

	protected virtual void OnDirectoryFinished(ReadOnlySpan<char> directory) { }

	public void Reset() { }

	protected virtual bool ShouldIncludeEntry(ref FileSystemEntry entry) { }

	protected virtual bool ShouldRecurseIntoEntry(ref FileSystemEntry entry) { }

	private object System.Collections.IEnumerator.get_Current() { }

	protected abstract TResult TransformEntry(ref FileSystemEntry entry) { }

}
