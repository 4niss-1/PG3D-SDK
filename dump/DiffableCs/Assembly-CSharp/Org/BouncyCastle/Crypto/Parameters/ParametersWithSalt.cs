namespace Org.BouncyCastle.Crypto.Parameters;

public class ParametersWithSalt : ICipherParameters
{
	private byte[] salt; //Field offset: 0x10
	private ICipherParameters parameters; //Field offset: 0x18

	public ICipherParameters Parameters
	{
		 get { } //Length: 5
	}

	public ParametersWithSalt(ICipherParameters parameters, byte[] salt) { }

	public ParametersWithSalt(ICipherParameters parameters, byte[] salt, int saltOff, int saltLen) { }

	public ICipherParameters get_Parameters() { }

	public byte[] GetSalt() { }

}
