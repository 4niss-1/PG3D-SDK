namespace Org.BouncyCastle.Math.Field;

internal class GF2Polynomial : IPolynomial
{
	protected readonly int[] exponents; //Field offset: 0x10

	public virtual int Degree
	{
		 get { } //Length: 48
	}

	internal GF2Polynomial(int[] exponents) { }

	public override bool Equals(object obj) { }

	public virtual int get_Degree() { }

	public virtual int[] GetExponentsPresent() { }

	public override int GetHashCode() { }

}
