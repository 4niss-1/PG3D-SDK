namespace Org.BouncyCastle.Crypto.Tls;

public class ServerName
{
	protected readonly byte mNameType; //Field offset: 0x10
	protected readonly object mName; //Field offset: 0x18

	public virtual object Name
	{
		 get { } //Length: 5
	}

	public virtual byte NameType
	{
		 get { } //Length: 5
	}

	public ServerName(byte nameType, object name) { }

	public virtual void Encode(Stream output) { }

	public virtual object get_Name() { }

	public virtual byte get_NameType() { }

	public virtual string GetHostName() { }

	protected static bool IsCorrectType(byte nameType, object name) { }

	public static ServerName Parse(Stream input) { }

}
