namespace Org.BouncyCastle.Asn1;

internal class DefiniteLengthInputStream : LimitedInputStream
{
	private static readonly byte[] EmptyBytes; //Field offset: 0x0
	private readonly int _originalLength; //Field offset: 0x40
	private int _remaining; //Field offset: 0x44

	internal int Remaining
	{
		 get { } //Length: 4
	}

	private static DefiniteLengthInputStream() { }

	internal DefiniteLengthInputStream(Stream inStream, int length) { }

	internal int get_Remaining() { }

	public override int Read(byte[] buf, int off, int len) { }

	internal void ReadAllIntoByteArray(byte[] buf) { }

	public override int ReadByte() { }

	internal byte[] ToArray() { }

}
