namespace Org.BouncyCastle.Crypto.Tls;

public class CertificateStatusRequest
{
	protected readonly byte mStatusType; //Field offset: 0x10
	protected readonly object mRequest; //Field offset: 0x18

	public virtual object Request
	{
		 get { } //Length: 5
	}

	public virtual byte StatusType
	{
		 get { } //Length: 5
	}

	public CertificateStatusRequest(byte statusType, object request) { }

	public virtual void Encode(Stream output) { }

	public virtual object get_Request() { }

	public virtual byte get_StatusType() { }

	public virtual OcspStatusRequest GetOcspStatusRequest() { }

	protected static bool IsCorrectType(byte statusType, object request) { }

	public static CertificateStatusRequest Parse(Stream input) { }

}
