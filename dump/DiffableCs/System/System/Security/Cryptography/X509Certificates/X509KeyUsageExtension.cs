namespace System.Security.Cryptography.X509Certificates;

public sealed class X509KeyUsageExtension : X509Extension
{
	internal const string oid; //Field offset: 0x0
	internal const string friendlyName; //Field offset: 0x0
	internal const X509KeyUsageFlags all; //Field offset: 0x0
	private X509KeyUsageFlags _keyUsages; //Field offset: 0x28
	private AsnDecodeStatus _status; //Field offset: 0x2C

	public X509KeyUsageFlags KeyUsages
	{
		 get { } //Length: 106
	}

	public X509KeyUsageExtension() { }

	public X509KeyUsageExtension(AsnEncodedData encodedKeyUsage, bool critical) { }

	public X509KeyUsageExtension(X509KeyUsageFlags keyUsages, bool critical) { }

	public override void CopyFrom(AsnEncodedData asnEncodedData) { }

	internal AsnDecodeStatus Decode(byte[] extension) { }

	internal byte[] Encode() { }

	public X509KeyUsageFlags get_KeyUsages() { }

	internal X509KeyUsageFlags GetValidFlags(X509KeyUsageFlags flags) { }

	internal override string ToString(bool multiLine) { }

}
