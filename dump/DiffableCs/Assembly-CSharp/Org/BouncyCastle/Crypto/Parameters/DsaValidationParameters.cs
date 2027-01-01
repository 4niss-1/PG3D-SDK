namespace Org.BouncyCastle.Crypto.Parameters;

public class DsaValidationParameters
{
	private readonly byte[] seed; //Field offset: 0x10
	private readonly int counter; //Field offset: 0x18
	private readonly int usageIndex; //Field offset: 0x1C

	public virtual int Counter
	{
		 get { } //Length: 4
	}

	public virtual int UsageIndex
	{
		 get { } //Length: 4
	}

	public DsaValidationParameters(byte[] seed, int counter) { }

	public DsaValidationParameters(byte[] seed, int counter, int usageIndex) { }

	public override bool Equals(object obj) { }

	protected virtual bool Equals(DsaValidationParameters other) { }

	public virtual int get_Counter() { }

	public virtual int get_UsageIndex() { }

	public override int GetHashCode() { }

	public virtual byte[] GetSeed() { }

}
