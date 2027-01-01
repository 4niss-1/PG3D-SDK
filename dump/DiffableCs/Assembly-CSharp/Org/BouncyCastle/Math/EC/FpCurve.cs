namespace Org.BouncyCastle.Math.EC;

public class FpCurve : AbstractFpCurve
{
	private const int FP_DEFAULT_COORDS; //Field offset: 0x0
	protected readonly BigInteger m_q; //Field offset: 0x50
	protected readonly BigInteger m_r; //Field offset: 0x58
	protected readonly FpPoint m_infinity; //Field offset: 0x60

	public override int FieldSize
	{
		 get { } //Length: 29
	}

	public override ECPoint Infinity
	{
		 get { } //Length: 5
	}

	public virtual BigInteger Q
	{
		 get { } //Length: 5
	}

	public FpCurve(BigInteger q, BigInteger a, BigInteger b) { }

	public FpCurve(BigInteger q, BigInteger a, BigInteger b, BigInteger order, BigInteger cofactor) { }

	protected FpCurve(BigInteger q, BigInteger r, ECFieldElement a, ECFieldElement b) { }

	protected FpCurve(BigInteger q, BigInteger r, ECFieldElement a, ECFieldElement b, BigInteger order, BigInteger cofactor) { }

	protected override ECCurve CloneCurve() { }

	protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression) { }

	protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression) { }

	public override ECFieldElement FromBigInteger(BigInteger x) { }

	public override int get_FieldSize() { }

	public override ECPoint get_Infinity() { }

	public virtual BigInteger get_Q() { }

	public override ECPoint ImportPoint(ECPoint p) { }

	public override bool SupportsCoordinateSystem(int coord) { }

}
