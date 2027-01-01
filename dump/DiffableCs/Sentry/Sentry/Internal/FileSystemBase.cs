namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal abstract class FileSystemBase : IFileSystem
{

	protected FileSystemBase() { }

	public abstract bool CreateDirectory(string path) { }

	public abstract bool CreateFileForWriting(string path, out Stream fileStream) { }

	public abstract bool DeleteFile(string path) { }

	public bool DirectoryExists(string path) { }

	public IEnumerable<string> EnumerateFiles(string path) { }

	public IEnumerable<string> EnumerateFiles(string path, string searchPattern) { }

	public bool FileExists(string path) { }

	public DateTimeOffset GetFileCreationTime(string path) { }

	public abstract bool MoveFile(string sourceFileName, string destFileName, bool overwrite = false) { }

	public Stream OpenFileForReading(string path) { }

	public string ReadAllTextFromFile(string path) { }

	public abstract bool WriteAllTextToFile(string path, string contents) { }

}
