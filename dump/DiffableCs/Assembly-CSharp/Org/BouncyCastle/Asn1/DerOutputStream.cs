namespace Org.BouncyCastle.Asn1;

public class DerOutputStream : FilterStream
{

	public DerOutputStream(Stream os) { }

	internal void WriteEncoded(int tag, byte[] bytes) { }

	internal void WriteEncoded(int tag, byte first, byte[] bytes) { }

	internal void WriteEncoded(int tag, byte[] bytes, int offset, int length) { }

	internal void WriteEncoded(int flags, int tagNo, byte[] bytes) { }

	private void WriteLength(int length) { }

	protected void WriteNull() { }

	[Obsolete("Use version taking an Asn1Encodable arg instead")]
	public virtual void WriteObject(object obj) { }

	public virtual void WriteObject(Asn1Encodable obj) { }

	public virtual void WriteObject(Asn1Object obj) { }

	internal void WriteTag(int flags, int tagNo) { }

}
