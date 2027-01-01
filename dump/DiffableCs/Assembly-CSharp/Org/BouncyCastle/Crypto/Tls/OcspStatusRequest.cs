namespace Org.BouncyCastle.Crypto.Tls;

public class OcspStatusRequest
{
	protected readonly IList mResponderIDList; //Field offset: 0x10
	protected readonly X509Extensions mRequestExtensions; //Field offset: 0x18

	public virtual X509Extensions RequestExtensions
	{
		 get { } //Length: 5
	}

	public virtual IList ResponderIDList
	{
		 get { } //Length: 5
	}

	public OcspStatusRequest(IList responderIDList, X509Extensions requestExtensions) { }

	public virtual void Encode(Stream output) { }

	public virtual X509Extensions get_RequestExtensions() { }

	public virtual IList get_ResponderIDList() { }

	public static OcspStatusRequest Parse(Stream input) { }

}
