namespace Org.BouncyCastle.Math.EC;

public class F2mFieldElement : ECFieldElement
{
	public const int Gnb; //Field offset: 0x0
	public const int Tpb; //Field offset: 0x0
	public const int Ppb; //Field offset: 0x0
	private int representation; //Field offset: 0x10
	private int m; //Field offset: 0x14
	private int[] ks; //Field offset: 0x18
	private LongArray x; //Field offset: 0x20

	public override int BitLength
	{
		 get { } //Length: 29
	}

	public override string FieldName
	{
		 get { } //Length: 44
	}

	public override int FieldSize
	{
		 get { } //Length: 4
	}

	public override bool IsOne
	{
		 get { } //Length: 29
	}

	public override bool IsZero
	{
		 get { } //Length: 29
	}

	public int K1
	{
		 get { } //Length: 38
	}

	public int K2
	{
		 get { } //Length: 51
	}

	public int K3
	{
		 get { } //Length: 51
	}

	public int M
	{
		 get { } //Length: 4
	}

	public int Representation
	{
		 get { } //Length: 4
	}

	public F2mFieldElement(int m, int k1, int k2, int k3, BigInteger x) { }

	public F2mFieldElement(int m, int k, BigInteger x) { }

	private F2mFieldElement(int m, int[] ks, LongArray x) { }

	public override ECFieldElement Add(ECFieldElement b) { }

	public override ECFieldElement AddOne() { }

	public static void CheckFieldElements(ECFieldElement a, ECFieldElement b) { }

	public override ECFieldElement Divide(ECFieldElement b) { }

	public virtual bool Equals(F2mFieldElement other) { }

	public override bool Equals(object obj) { }

	public override int get_BitLength() { }

	public override string get_FieldName() { }

	public override int get_FieldSize() { }

	public override bool get_IsOne() { }

	public override bool get_IsZero() { }

	public int get_K1() { }

	public int get_K2() { }

	public int get_K3() { }

	public int get_M() { }

	public int get_Representation() { }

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
