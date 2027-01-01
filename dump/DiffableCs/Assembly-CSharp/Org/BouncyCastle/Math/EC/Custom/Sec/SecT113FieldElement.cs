namespace Org.BouncyCastle.Math.EC.Custom.Sec;

internal class SecT113FieldElement : ECFieldElement
{
	protected internal readonly ulong[] x; //Field offset: 0x10

	public override string FieldName
	{
		 get { } //Length: 44
	}

	public override int FieldSize
	{
		 get { } //Length: 6
	}

	public override bool IsOne
	{
		 get { } //Length: 11
	}

	public override bool IsZero
	{
		 get { } //Length: 11
	}

	public virtual int K1
	{
		 get { } //Length: 6
	}

	public virtual int K2
	{
		 get { } //Length: 3
	}

	public virtual int K3
	{
		 get { } //Length: 3
	}

	public virtual int M
	{
		 get { } //Length: 6
	}

	public virtual int Representation
	{
		 get { } //Length: 6
	}

	public SecT113FieldElement(BigInteger x) { }

	public SecT113FieldElement() { }

	protected internal SecT113FieldElement(ulong[] x) { }

	public override ECFieldElement Add(ECFieldElement b) { }

	public override ECFieldElement AddOne() { }

	public override ECFieldElement Divide(ECFieldElement b) { }

	public virtual bool Equals(SecT113FieldElement other) { }

	public override bool Equals(ECFieldElement other) { }

	public override bool Equals(object obj) { }

	public override string get_FieldName() { }

	public override int get_FieldSize() { }

	public override bool get_IsOne() { }

	public override bool get_IsZero() { }

	public virtual int get_K1() { }

	public virtual int get_K2() { }

	public virtual int get_K3() { }

	public virtual int get_M() { }

	public virtual int get_Representation() { }

	public override int GetHashCode() { }

	public override ECFieldElement Invert() { }

	public override ECFieldElement Multiply(ECFieldElement b) { }

	public override ECFieldElement MultiplyMinusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y) { }

	public override ECFieldElement MultiplyPlusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y) { }

	public override ECFieldElement Negate() { }

	public override ECFieldElement Sqrt() { }

	public override ECFieldElement Square() { }

	public override ECFieldElement SquareMinusProduct(ECFieldElement x, ECFieldElement y) { }

	public override ECFieldElement SquarePlusProduct(ECFieldElement x, ECFieldElement y) { }

	public override ECFieldElement SquarePow(int pow) { }

	public override ECFieldElement Subtract(ECFieldElement b) { }

	public override bool TestBitZero() { }

	public override BigInteger ToBigInteger() { }

}
