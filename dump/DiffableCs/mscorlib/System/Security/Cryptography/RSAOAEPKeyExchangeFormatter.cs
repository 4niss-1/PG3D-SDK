namespace System.Security.Cryptography;

[ComVisible(True)]
public class RSAOAEPKeyExchangeFormatter : AsymmetricKeyExchangeFormatter
{
	private byte[] ParameterValue; //Field offset: 0x10
	private RSA _rsaKey; //Field offset: 0x18
	private Nullable<bool> _rsaOverridesEncrypt; //Field offset: 0x20
	private RandomNumberGenerator RngValue; //Field offset: 0x28

	private bool OverridesEncrypt
	{
		 get { } //Length: 504
	}

	public byte[] Parameter
	{
		 get { } //Length: 121
		 set { } //Length: 200
	}

	public override string Parameters
	{
		 get { } //Length: 3
	}

	public RandomNumberGenerator Rng
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public RSAOAEPKeyExchangeFormatter() { }

	public RSAOAEPKeyExchangeFormatter(AsymmetricAlgorithm key) { }

	public override byte[] CreateKeyExchange(byte[] rgbData) { }

	public override byte[] CreateKeyExchange(byte[] rgbData, Type symAlgType) { }

	private bool get_OverridesEncrypt() { }

	public byte[] get_Parameter() { }

	public override string get_Parameters() { }

	public RandomNumberGenerator get_Rng() { }

	public void set_Parameter(byte[] value) { }

	public void set_Rng(RandomNumberGenerator value) { }

	public override void SetKey(AsymmetricAlgorithm key) { }

}
