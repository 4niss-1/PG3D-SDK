namespace Mono.Btls;

internal class X509CertificateImplBtls : X509Certificate2ImplUnix
{
	private MonoBtlsX509 x509; //Field offset: 0xB0
	private MonoBtlsKey nativePrivateKey; //Field offset: 0xB8
	private X509CertificateImplCollection intermediateCerts; //Field offset: 0xC0

	public override bool HasPrivateKey
	{
		 get { } //Length: 12
	}

	internal override X509CertificateImplCollection IntermediateCertificates
	{
		 get { } //Length: 8
	}

	public override bool IsValid
	{
		 get { } //Length: 27
	}

	internal MonoBtlsKey NativePrivateKey
	{
		 get { } //Length: 29
	}

	public override AsymmetricAlgorithm PrivateKey
	{
		 get { } //Length: 52
		 set { } //Length: 206
	}

	internal MonoBtlsX509 X509
	{
		 get { } //Length: 29
	}

	internal X509CertificateImplBtls(MonoBtlsX509 x509) { }

	private X509CertificateImplBtls(X509CertificateImplBtls other) { }

	internal X509CertificateImplBtls(byte[] data, MonoBtlsX509Format format) { }

	internal X509CertificateImplBtls(byte[] data, SafePasswordHandle password, X509KeyStorageFlags keyStorageFlags) { }

	public override X509CertificateImpl Clone() { }

	protected override void Dispose(bool disposing) { }

	public override bool get_HasPrivateKey() { }

	internal override X509CertificateImplCollection get_IntermediateCertificates() { }

	public override bool get_IsValid() { }

	internal MonoBtlsKey get_NativePrivateKey() { }

	public override AsymmetricAlgorithm get_PrivateKey() { }

	internal MonoBtlsX509 get_X509() { }

	public override DSA GetDSAPrivateKey() { }

	protected override byte[] GetRawCertData() { }

	public override RSA GetRSAPrivateKey() { }

	private void Import(byte[] data) { }

	private void ImportAuthenticode(byte[] data) { }

	private void ImportPkcs12(byte[] data, SafePasswordHandle password) { }

	public override void set_PrivateKey(AsymmetricAlgorithm value) { }

	public override bool Verify(X509Certificate2 thisCertificate) { }

}
