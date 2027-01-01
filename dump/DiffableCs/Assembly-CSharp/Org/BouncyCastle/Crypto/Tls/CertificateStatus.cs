namespace Org.BouncyCastle.Crypto.Tls;

public class CertificateStatus
{
	protected readonly byte mStatusType; //Field offset: 0x10
	protected readonly object mResponse; //Field offset: 0x18

	public virtual object Response
	{
		 get { } //Length: 5
	}

	public virtual byte StatusType
	{
		 get { } //Length: 5
	}

	public CertificateStatus(byte statusType, object response) { }

	public virtual void Encode(Stream output) { }

	public virtual object get_Response() { }

	public virtual byte get_StatusType() { }

	public virtual OcspResponse GetOcspResponse() { }

	protected static bool IsCorrectType(byte statusType, object response) { }

	public static CertificateStatus Parse(Stream input) { }

}
