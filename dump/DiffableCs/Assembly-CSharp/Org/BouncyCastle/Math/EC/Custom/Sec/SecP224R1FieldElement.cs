namespace Org.BouncyCastle.Math.EC.Custom.Sec;

internal class SecP224R1FieldElement : ECFieldElement
{
	public static readonly BigInteger Q; //Field offset: 0x0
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

	private static SecP224R1FieldElement() { }

	protected internal SecP224R1FieldElement(uint[] x) { }

	public SecP224R1FieldElement(BigInteger x) { }

	public SecP224R1FieldElement() { }

	public override ECFieldElement Add(ECFieldElement b) { }

	public override ECFieldElement AddOne() { }

	public override ECFieldElement Divide(ECFieldElement b) { }

	public virtual bool Equals(SecP224R1FieldElement other) { }

	public override bool Equals(ECFieldElement other) { }

	public override bool Equals(object obj) { }

	public override string get_FieldName() { }

	public override int get_FieldSize() { }

	public override bool get_IsOne() { }

	public override bool get_IsZero() { }

	public override int GetHashCode() { }

	public override ECFieldElement Invert() { }

	private static bool IsSquare(uint[] x) { }

	public override ECFieldElement Multiply(ECFieldElement b) { }

	public override ECFieldElement Negate() { }

	private static void RM(uint[] nc, uint[] d0, uint[] e0, uint[] d1, uint[] e1, uint[] f1, uint[] t) { }

	private static void RP(uint[] nc, uint[] d1, uint[] e1, uint[] f1, uint[] t) { }

	private static void RS(uint[] d, uint[] e, uint[] f, uint[] t) { }

	public override ECFieldElement Sqrt() { }

	public override ECFieldElement Square() { }

	public override ECFieldElement Subtract(ECFieldElement b) { }

	public override bool TestBitZero() { }

	public override BigInteger ToBigInteger() { }

	private static bool TrySqrt(uint[] nc, uint[] r, uint[] t) { }

}
