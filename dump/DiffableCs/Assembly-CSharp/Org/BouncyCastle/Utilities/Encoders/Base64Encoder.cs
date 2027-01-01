namespace Org.BouncyCastle.Utilities.Encoders;

public class Base64Encoder : IEncoder
{
	protected readonly byte[] encodingTable; //Field offset: 0x10
	protected byte padding; //Field offset: 0x18
	protected readonly byte[] decodingTable; //Field offset: 0x20

	public Base64Encoder() { }

	public int Decode(byte[] data, int off, int length, Stream outStream) { }

	private int decodeLastBlock(Stream outStream, char c1, char c2, char c3, char c4) { }

	public int DecodeString(string data, Stream outStream) { }

	public int Encode(byte[] data, int off, int length, Stream outStream) { }

	private bool ignore(char c) { }

	protected void InitialiseDecodingTable() { }

	private int nextI(byte[] data, int i, int finish) { }

	private int nextI(string data, int i, int finish) { }

}
