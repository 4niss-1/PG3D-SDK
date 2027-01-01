namespace Org.BouncyCastle.Math.Field;

internal class GenericPolynomialExtensionField : IPolynomialExtensionField, IExtensionField, IFiniteField
{
	protected readonly IFiniteField subfield; //Field offset: 0x10
	protected readonly IPolynomial minimalPolynomial; //Field offset: 0x18

	public virtual BigInteger Characteristic
	{
		 get { } //Length: 70
	}

	public virtual int Degree
	{
		 get { } //Length: 70
	}

	public virtual int Dimension
	{
		 get { } //Length: 124
	}

	public virtual IPolynomial MinimalPolynomial
	{
		 get { } //Length: 5
	}

	public virtual IFiniteField Subfield
	{
		 get { } //Length: 5
	}

	internal GenericPolynomialExtensionField(IFiniteField subfield, IPolynomial polynomial) { }

	public override bool Equals(object obj) { }

	public virtual BigInteger get_Characteristic() { }

	public virtual int get_Degree() { }

	public virtual int get_Dimension() { }

	public virtual IPolynomial get_MinimalPolynomial() { }

	public virtual IFiniteField get_Subfield() { }

	public override int GetHashCode() { }

}
