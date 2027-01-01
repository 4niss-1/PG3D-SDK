namespace MoonSharp.Interpreter.CoreLib.IO;

internal abstract class StreamFileUserDataBase : FileUserDataBase
{
	protected Stream m_Stream; //Field offset: 0x18
	protected StreamReader m_Reader; //Field offset: 0x20
	protected StreamWriter m_Writer; //Field offset: 0x28
	protected bool m_Closed; //Field offset: 0x30

	protected StreamFileUserDataBase() { }

	private void CheckFileIsNotClosed() { }

	protected override string Close() { }

	protected override bool Eof() { }

	public override bool flush() { }

	protected void Initialize(Stream stream, StreamReader reader, StreamWriter writer) { }

	protected internal override bool isopen() { }

	protected override char Peek() { }

	protected override string ReadBuffer(int p) { }

	protected override string ReadLine() { }

	protected override string ReadToEnd() { }

	public override long seek(string whence, long offset) { }

	public override bool setvbuf(string mode) { }

	protected override void Write(string value) { }

}
