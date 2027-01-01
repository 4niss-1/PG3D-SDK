namespace System.Security.Cryptography;

[ComVisible(True)]
public class RSAPKCS1KeyExchangeFormatter : AsymmetricKeyExchangeFormatter
{
	private RandomNumberGenerator RngValue; //Field offset: 0x10
	private RSA _rsaKey; //Field offset: 0x18
	private Nullable<bool> _rsaOverridesEncrypt; //Field offset: 0x20

	private bool OverridesEncrypt
	{
		 get { } //Length: 504
	}

	public override string Parameters
	{
		 get { } //Length: 44
	}

	public RandomNumberGenerator Rng
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public RSAPKCS1KeyExchangeFormatter() { }

	public RSAPKCS1KeyExchangeFormatter(AsymmetricAlgorithm key) { }

	public override byte[] CreateKeyExchange(byte[] rgbData) { }

	public override byte[] CreateKeyExchange(byte[] rgbData, Type symAlgType) { }

	private bool get_OverridesEncrypt() { }

	public override string get_Parameters() { }

	public RandomNumberGenerator get_Rng() { }

	public void set_Rng(RandomNumberGenerator value) { }

	public override void SetKey(AsymmetricAlgorithm key) { }

}
