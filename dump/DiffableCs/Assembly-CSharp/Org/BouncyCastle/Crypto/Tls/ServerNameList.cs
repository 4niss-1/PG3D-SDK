namespace Org.BouncyCastle.Crypto.Tls;

public class ServerNameList
{
	protected readonly IList mServerNameList; //Field offset: 0x10

	public virtual IList ServerNames
	{
		 get { } //Length: 5
	}

	public ServerNameList(IList serverNameList) { }

	private static byte[] CheckNameType(byte[] nameTypesSeen, byte nameType) { }

	public virtual void Encode(Stream output) { }

	public virtual IList get_ServerNames() { }

	public static ServerNameList Parse(Stream input) { }

}
