namespace System.Security.Cryptography.X509Certificates;

public sealed class X509EnhancedKeyUsageExtension : X509Extension
{
	private OidCollection _enhKeyUsage; //Field offset: 0x28
	private AsnDecodeStatus _status; //Field offset: 0x30

	public OidCollection EnhancedKeyUsages
	{
		 get { } //Length: 394
	}

	public X509EnhancedKeyUsageExtension() { }

	public X509EnhancedKeyUsageExtension(AsnEncodedData encodedEnhancedKeyUsages, bool critical) { }

	public X509EnhancedKeyUsageExtension(OidCollection enhancedKeyUsages, bool critical) { }

	public override void CopyFrom(AsnEncodedData asnEncodedData) { }

	internal AsnDecodeStatus Decode(byte[] extension) { }

	internal byte[] Encode() { }

	public OidCollection get_EnhancedKeyUsages() { }

	internal override string ToString(bool multiLine) { }

}
