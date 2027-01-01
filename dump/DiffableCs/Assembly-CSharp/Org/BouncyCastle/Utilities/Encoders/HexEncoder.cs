namespace Org.BouncyCastle.Utilities.Encoders;

public class HexEncoder : IEncoder
{
	protected readonly byte[] encodingTable; //Field offset: 0x10
	protected readonly byte[] decodingTable; //Field offset: 0x18

	public HexEncoder() { }

	public int Decode(byte[] data, int off, int length, Stream outStream) { }

	public int DecodeString(string data, Stream outStream) { }

	public int Encode(byte[] data, int off, int length, Stream outStream) { }

	private static bool Ignore(char c) { }

	protected void InitialiseDecodingTable() { }

}
