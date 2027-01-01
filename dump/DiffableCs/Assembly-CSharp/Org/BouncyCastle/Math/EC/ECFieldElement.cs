namespace Org.BouncyCastle.Math.EC;

public abstract class ECFieldElement
{

	public virtual int BitLength
	{
		 get { } //Length: 47
	}

	public abstract string FieldName
	{
		 get { } //Length: 0
	}

	public abstract int FieldSize
	{
		 get { } //Length: 0
	}

	public virtual bool IsOne
	{
		 get { } //Length: 34
	}

	public virtual bool IsZero
	{
		 get { } //Length: 45
	}

	protected ECFieldElement() { }

	public abstract ECFieldElement Add(ECFieldElement b) { }

	public abstract ECFieldElement AddOne() { }

	public abstract ECFieldElement Divide(ECFieldElement b) { }

	public virtual bool Equals(ECFieldElement other) { }

	public override bool Equals(object obj) { }

	public virtual int get_BitLength() { }

	public abstract string get_FieldName() { }

	public abstract int get_FieldSize() { }

	public virtual bool get_IsOne() { }

	public virtual bool get_IsZero() { }

	public virtual byte[] GetEncoded() { }

	public override int GetHashCode() { }

	public abstract ECFieldElement Invert() { }

	public abstract ECFieldElement Multiply(ECFieldElement b) { }

	public virtual ECFieldElement MultiplyMinusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y) { }

	public virtual ECFieldElement MultiplyPlusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y) { }

	public abstract ECFieldElement Negate() { }

	public abstract ECFieldElement Sqrt() { }

	public abstract ECFieldElement Square() { }

	public virtual ECFieldElement SquareMinusProduct(ECFieldElement x, ECFieldElement y) { }

	public virtual ECFieldElement SquarePlusProduct(ECFieldElement x, ECFieldElement y) { }

	public virtual ECFieldElement SquarePow(int pow) { }

	public abstract ECFieldElement Subtract(ECFieldElement b) { }

	public virtual bool TestBitZero() { }

	public abstract BigInteger ToBigInteger() { }

	public override string ToString() { }

}
