namespace Org.BouncyCastle.Crypto.Parameters;

public class DHValidationParameters
{
	private readonly byte[] seed; //Field offset: 0x10
	private readonly int counter; //Field offset: 0x18

	public int Counter
	{
		 get { } //Length: 4
	}

	public DHValidationParameters(byte[] seed, int counter) { }

	public override bool Equals(object obj) { }

	protected bool Equals(DHValidationParameters other) { }

	public int get_Counter() { }

	public override int GetHashCode() { }

	public byte[] GetSeed() { }

}
