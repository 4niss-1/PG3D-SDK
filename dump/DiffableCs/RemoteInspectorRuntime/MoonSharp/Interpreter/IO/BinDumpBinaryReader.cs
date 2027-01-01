namespace MoonSharp.Interpreter.IO;

internal class BinDumpBinaryReader : BinaryReader
{
	private List<string> m_Strings; //Field offset: 0x48

	public BinDumpBinaryReader(Stream s) { }

	public BinDumpBinaryReader(Stream s, Encoding e) { }

	public override int ReadInt32() { }

	public override string ReadString() { }

	public override uint ReadUInt32() { }

}
