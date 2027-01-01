namespace MoonSharp.Interpreter.IO;

internal class BinDumpBinaryWriter : BinaryWriter
{
	private Dictionary<string, int> m_StringMap; //Field offset: 0x48

	public BinDumpBinaryWriter(Stream s) { }

	public BinDumpBinaryWriter(Stream s, Encoding e) { }

	public override void Write(uint value) { }

	public override void Write(int value) { }

	public override void Write(string value) { }

}
