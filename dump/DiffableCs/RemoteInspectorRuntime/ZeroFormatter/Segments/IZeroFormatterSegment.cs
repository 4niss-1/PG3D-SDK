namespace ZeroFormatter.Segments;

internal interface IZeroFormatterSegment
{

	public bool CanDirectCopy() { }

	public ArraySegment<byte> GetBufferReference() { }

	public int Serialize(ref byte[] targetBytes, int offset) { }

}
