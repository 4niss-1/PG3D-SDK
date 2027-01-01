namespace Org.BouncyCastle.Utilities.IO;

public class TeeInputStream : BaseInputStream
{
	private readonly Stream input; //Field offset: 0x30
	private readonly Stream tee; //Field offset: 0x38

	public TeeInputStream(Stream input, Stream tee) { }

	public override void Close() { }

	public override int Read(byte[] buf, int off, int len) { }

	public override int ReadByte() { }

}
