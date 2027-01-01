namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class ReadWriteFileSystem : FileSystemBase
{

	public ReadWriteFileSystem() { }

	public override bool CreateDirectory(string path) { }

	public override bool CreateFileForWriting(string path, out Stream fileStream) { }

	public override bool DeleteFile(string path) { }

	public override bool MoveFile(string sourceFileName, string destFileName, bool overwrite = false) { }

	public override bool WriteAllTextToFile(string path, string contents) { }

}
