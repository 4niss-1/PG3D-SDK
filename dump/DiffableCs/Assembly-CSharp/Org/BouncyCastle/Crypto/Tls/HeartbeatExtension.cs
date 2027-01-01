namespace Org.BouncyCastle.Crypto.Tls;

public class HeartbeatExtension
{
	protected readonly byte mMode; //Field offset: 0x10

	public virtual byte Mode
	{
		 get { } //Length: 5
	}

	public HeartbeatExtension(byte mode) { }

	public virtual void Encode(Stream output) { }

	public virtual byte get_Mode() { }

	public static HeartbeatExtension Parse(Stream input) { }

}
