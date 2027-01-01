namespace Org.BouncyCastle.Math.Field;

internal class PrimeField : IFiniteField
{
	protected readonly BigInteger characteristic; //Field offset: 0x10

	public virtual BigInteger Characteristic
	{
		 get { } //Length: 5
	}

	public virtual int Dimension
	{
		 get { } //Length: 6
	}

	internal PrimeField(BigInteger characteristic) { }

	public override bool Equals(object obj) { }

	public virtual BigInteger get_Characteristic() { }

	public virtual int get_Dimension() { }

	public override int GetHashCode() { }

}
