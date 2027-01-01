namespace System.IO.Enumeration;

[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
public struct FileSystemEntry
{
	internal FILE_FULL_DIR_INFORMATION* _info; //Field offset: 0x0
	[CompilerGenerated]
	private ReadOnlySpan<char> <Directory>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private ReadOnlySpan<char> <RootDirectory>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ReadOnlySpan<char> <OriginalRootDirectory>k__BackingField; //Field offset: 0x28

	public FileAttributes Attributes
	{
		 get { } //Length: 25
	}

	public ReadOnlySpan<char> Directory
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public ReadOnlySpan<char> FileName
	{
		 get { } //Length: 40
	}

	public bool IsDirectory
	{
		 get { } //Length: 29
	}

	public ReadOnlySpan<char> OriginalRootDirectory
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public ReadOnlySpan<char> RootDirectory
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public FileAttributes get_Attributes() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ReadOnlySpan<char> get_Directory() { }

	public ReadOnlySpan<char> get_FileName() { }

	public bool get_IsDirectory() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ReadOnlySpan<char> get_OriginalRootDirectory() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ReadOnlySpan<char> get_RootDirectory() { }

	internal static void Initialize(ref FileSystemEntry entry, FILE_FULL_DIR_INFORMATION* info, ReadOnlySpan<char> directory, ReadOnlySpan<char> rootDirectory, ReadOnlySpan<char> originalRootDirectory) { }

	[CompilerGenerated]
	private void set_Directory(ReadOnlySpan<char> value) { }

	[CompilerGenerated]
	private void set_OriginalRootDirectory(ReadOnlySpan<char> value) { }

	[CompilerGenerated]
	private void set_RootDirectory(ReadOnlySpan<char> value) { }

	public FileSystemInfo ToFileSystemInfo() { }

	public string ToSpecifiedFullPath() { }

}
