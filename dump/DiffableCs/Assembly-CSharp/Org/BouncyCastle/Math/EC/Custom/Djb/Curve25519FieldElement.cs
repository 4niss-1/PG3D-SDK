namespace Org.BouncyCastle.Math.EC.Custom.Djb;

internal class Curve25519FieldElement : ECFieldElement
{
	public static readonly BigInteger Q; //Field offset: 0x0
	private static readonly uint[] PRECOMP_POW2; //Field offset: 0x8
	protected internal readonly uint[] x; //Field offset: 0x10

	public override string FieldName
	{
		 get { } //Length: 44
	}

	public override int FieldSize
	{
		 get { } //Length: 94
	}

	public override bool IsOne
	{
		 get { } //Length: 11
	}

	public override bool IsZero
	{
		 get { } //Length: 11
	}

	private static Curve25519FieldElement() { }

	protected internal Curve25519FieldElement(uint[] x) { }

	public Curve25519FieldElement(BigInteger x) { }

	public Curve25519FieldElement() { }

	public override ECFieldElement Add(ECFieldElement b) { }

	public override ECFieldElement AddOne() { }

	public override ECFieldElement Divide(ECFieldElement b) { }

	public virtual bool Equals(Curve25519FieldElement other) { }

	public override bool Equals(ECFieldElement other) { }

	public override bool Equals(object obj) { }

	public override string get_FieldName() { }

	public override int get_FieldSize() { }

	public override bool get_IsOne() { }

	public override bool get_IsZero() { }

	public override int GetHashCode() { }

	public override ECFieldElement Invert() { }

	public override ECFieldElement Multiply(ECFieldElement b) { }

	public override ECFieldElement Negate() { }

	public override ECFieldElement Sqrt() { }

	public override ECFieldElement Square() { }

	public override ECFieldElement Subtract(ECFieldElement b) { }

	public override bool TestBitZero() { }

	public override BigInteger ToBigInteger() { }

}
