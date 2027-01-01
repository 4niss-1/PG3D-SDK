namespace Mono.Btls;

internal class X509PalImplBtls : X509PalImpl
{
	[CompilerGenerated]
	private readonly MonoBtlsProvider <Provider>k__BackingField; //Field offset: 0x10

	private MonoBtlsProvider Provider
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public X509PalImplBtls(MonoTlsProvider provider) { }

	[CompilerGenerated]
	private MonoBtlsProvider get_Provider() { }

	public override X509CertificateImpl Import(byte[] data) { }

	public override X509Certificate2Impl Import(byte[] data, SafePasswordHandle password, X509KeyStorageFlags keyStorageFlags) { }

	public override X509Certificate2Impl Import(X509Certificate cert) { }

}
