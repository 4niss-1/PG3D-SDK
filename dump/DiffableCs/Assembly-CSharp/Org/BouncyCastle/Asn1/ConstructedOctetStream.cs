namespace Org.BouncyCastle.Asn1;

internal class ConstructedOctetStream : BaseInputStream
{
	private readonly Asn1StreamParser _parser; //Field offset: 0x30
	private bool _first; //Field offset: 0x38
	private Stream _currentStream; //Field offset: 0x40

	internal ConstructedOctetStream(Asn1StreamParser parser) { }

	public override int Read(byte[] buffer, int offset, int count) { }

	public override int ReadByte() { }

}
