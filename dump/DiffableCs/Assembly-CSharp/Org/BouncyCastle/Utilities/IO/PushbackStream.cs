namespace Org.BouncyCastle.Utilities.IO;

public class PushbackStream : FilterStream
{
	private int buf; //Field offset: 0x30

	public PushbackStream(Stream s) { }

	public override int Read(byte[] buffer, int offset, int count) { }

	public override int ReadByte() { }

	public virtual void Unread(int b) { }

}
