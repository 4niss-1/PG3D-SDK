namespace Org.BouncyCastle.Math.EC;

public class FpFieldElement : ECFieldElement
{
	private readonly BigInteger q; //Field offset: 0x10
	private readonly BigInteger r; //Field offset: 0x18
	private readonly BigInteger x; //Field offset: 0x20

	public override string FieldName
	{
		 get { } //Length: 44
	}

	public override int FieldSize
	{
		 get { } //Length: 29
	}

	public BigInteger Q
	{
		 get { } //Length: 5
	}

	public FpFieldElement(BigInteger q, BigInteger x) { }

	internal FpFieldElement(BigInteger q, BigInteger r, BigInteger x) { }

	public override ECFieldElement Add(ECFieldElement b) { }

	public override ECFieldElement AddOne() { }

	internal static BigInteger CalculateResidue(BigInteger p) { }

	private ECFieldElement CheckSqrt(ECFieldElement z) { }

	public override ECFieldElement Divide(ECFieldElement b) { }

	public override bool Equals(object obj) { }

	public virtual bool Equals(FpFieldElement other) { }

	public override string get_FieldName() { }

	public override int get_FieldSize() { }

	public BigInteger get_Q() { }

	public override int GetHashCode() { }

	public override ECFieldElement Invert() { }

	private BigInteger[] LucasSequence(BigInteger P, BigInteger Q, BigInteger k) { }

	protected virtual BigInteger ModAdd(BigInteger x1, BigInteger x2) { }

	protected virtual BigInteger ModDouble(BigInteger x) { }

	protected virtual BigInteger ModHalf(BigInteger x) { }

	protected virtual BigInteger ModHalfAbs(BigInteger x) { }

	protected virtual BigInteger ModInverse(BigInteger x) { }

	protected virtual BigInteger ModMult(BigInteger x1, BigInteger x2) { }

	protected virtual BigInteger ModReduce(BigInteger x) { }

	protected virtual BigInteger ModSubtract(BigInteger x1, BigInteger x2) { }

	public override ECFieldElement Multiply(ECFieldElement b) { }

	public override ECFieldElement MultiplyMinusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y) { }

	public override ECFieldElement MultiplyPlusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y) { }

	public override ECFieldElement Negate() { }

	public override ECFieldElement Sqrt() { }

	public override ECFieldElement Square() { }

	public override ECFieldElement SquareMinusProduct(ECFieldElement x, ECFieldElement y) { }

	public override ECFieldElement SquarePlusProduct(ECFieldElement x, ECFieldElement y) { }

	public override ECFieldElement Subtract(ECFieldElement b) { }

	public override BigInteger ToBigInteger() { }

}
