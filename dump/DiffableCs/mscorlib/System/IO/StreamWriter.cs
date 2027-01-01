namespace System.IO;

public class StreamWriter : TextWriter
{
	public static readonly StreamWriter Null; //Field offset: 0x0
	private Stream _stream; //Field offset: 0x30
	private Encoding _encoding; //Field offset: 0x38
	private Encoder _encoder; //Field offset: 0x40
	private byte[] _byteBuffer; //Field offset: 0x48
	private char[] _charBuffer; //Field offset: 0x50
	private int _charPos; //Field offset: 0x58
	private int _charLen; //Field offset: 0x5C
	private bool _autoFlush; //Field offset: 0x60
	private bool _haveWrittenPreamble; //Field offset: 0x61
	private bool _closable; //Field offset: 0x62
	private Task _asyncWriteTask; //Field offset: 0x68

	public virtual bool AutoFlush
	{
		 set { } //Length: 125
	}

	public virtual Stream BaseStream
	{
		 get { } //Length: 5
	}

	public override Encoding Encoding
	{
		 get { } //Length: 5
	}

	internal bool LeaveOpen
	{
		 get { } //Length: 8
	}

	private static Encoding UTF8NoBOM
	{
		 get { } //Length: 64
	}

	private static StreamWriter() { }

	public StreamWriter(string path, bool append, Encoding encoding, int bufferSize) { }

	public StreamWriter(string path, bool append) { }

	internal StreamWriter() { }

	public StreamWriter(Stream stream) { }

	public StreamWriter(Stream stream, Encoding encoding) { }

	public StreamWriter(Stream stream, Encoding encoding, int bufferSize) { }

	public StreamWriter(Stream stream, Encoding encoding, int bufferSize, bool leaveOpen) { }

	public StreamWriter(string path) { }

	private void CheckAsyncTaskInProgress() { }

	public override void Close() { }

	protected override void Dispose(bool disposing) { }

	public override void Flush() { }

	private void Flush(bool flushStream, bool flushEncoder) { }

	public virtual Stream get_BaseStream() { }

	public override Encoding get_Encoding() { }

	internal bool get_LeaveOpen() { }

	private static Encoding get_UTF8NoBOM() { }

	private void Init(Stream streamArg, Encoding encodingArg, int bufferSize, bool shouldLeaveOpen) { }

	public virtual void set_AutoFlush(bool value) { }

	private static void ThrowAsyncIOInProgress() { }

	public override void Write(char value) { }

	public override void Write(char[] buffer) { }

	public override void Write(char[] buffer, int index, int count) { }

	public override void Write(string value) { }

	public override void WriteLine(string value) { }

	private void WriteSpan(ReadOnlySpan<char> buffer, bool appendNewLine) { }

}
