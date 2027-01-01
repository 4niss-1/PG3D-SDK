namespace Org.BouncyCastle.Utilities.IO;

public class TeeOutputStream : BaseOutputStream
{
	private readonly Stream output; //Field offset: 0x30
	private readonly Stream tee; //Field offset: 0x38

	public TeeOutputStream(Stream output, Stream tee) { }

	public override void Close() { }

	public override void Write(byte[] buffer, int offset, int count) { }

	public override void WriteByte(byte b) { }

}
