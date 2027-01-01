namespace System.IO;

public abstract class FileSystemInfo : MarshalByRefObject, ISerializable
{
	private WIN32_FILE_ATTRIBUTE_DATA _data; //Field offset: 0x18
	private int _dataInitialized; //Field offset: 0x3C
	protected string FullPath; //Field offset: 0x40
	protected string OriginalPath; //Field offset: 0x48
	internal string _name; //Field offset: 0x50

	public FileAttributes Attributes
	{
		 get { } //Length: 109
	}

	public DateTime CreationTime
	{
		 get { } //Length: 269
	}

	internal DateTimeOffset CreationTimeCore
	{
		 get { } //Length: 141
	}

	public DateTime CreationTimeUtc
	{
		 get { } //Length: 194
	}

	public virtual bool Exists
	{
		 get { } //Length: 129
	}

	internal bool ExistsCore
	{
		 get { } //Length: 126
	}

	public virtual string FullName
	{
		 get { } //Length: 5
	}

	internal DateTimeOffset LastWriteTimeCore
	{
		 get { } //Length: 141
	}

	public DateTime LastWriteTimeUtc
	{
		 get { } //Length: 194
	}

	internal long LengthCore
	{
		 get { } //Length: 119
	}

	public virtual string Name
	{
		 get { } //Length: 5
	}

	internal string NormalizedPath
	{
		 get { } //Length: 139
	}

	protected FileSystemInfo() { }

	protected FileSystemInfo(SerializationInfo info, StreamingContext context) { }

	internal static FileSystemInfo Create(string fullPath, ref FileSystemEntry findData) { }

	public abstract void Delete() { }

	private void EnsureDataInitialized() { }

	public FileAttributes get_Attributes() { }

	public DateTime get_CreationTime() { }

	internal DateTimeOffset get_CreationTimeCore() { }

	public DateTime get_CreationTimeUtc() { }

	public virtual bool get_Exists() { }

	internal bool get_ExistsCore() { }

	public virtual string get_FullName() { }

	internal DateTimeOffset get_LastWriteTimeCore() { }

	public DateTime get_LastWriteTimeUtc() { }

	internal long get_LengthCore() { }

	public virtual string get_Name() { }

	internal string get_NormalizedPath() { }

	[ComVisible(False)]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	internal void Init(FILE_FULL_DIR_INFORMATION* info) { }

	internal void Invalidate() { }

	public void Refresh() { }

	public override string ToString() { }

}
