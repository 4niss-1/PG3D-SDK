namespace Org.BouncyCastle.Crypto.Parameters;

public class ParametersWithSBox : ICipherParameters
{
	private ICipherParameters parameters; //Field offset: 0x10
	private byte[] sBox; //Field offset: 0x18

	public ICipherParameters Parameters
	{
		 get { } //Length: 5
	}

	public ParametersWithSBox(ICipherParameters parameters, byte[] sBox) { }

	public ICipherParameters get_Parameters() { }

	public byte[] GetSBox() { }

}
