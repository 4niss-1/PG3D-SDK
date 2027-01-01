namespace Org.BouncyCastle.Math.EC.Custom.Sec;

internal class SecT571R1Curve : AbstractF2mCurve
{
	private const int SecT571R1_DEFAULT_COORDS; //Field offset: 0x0
	internal static readonly SecT571FieldElement SecT571R1_B; //Field offset: 0x0
	internal static readonly SecT571FieldElement SecT571R1_B_SQRT; //Field offset: 0x8
	protected readonly SecT571R1Point m_infinity; //Field offset: 0x58

	public override int FieldSize
	{
		 get { } //Length: 6
	}

	public override ECPoint Infinity
	{
		 get { } //Length: 5
	}

	public override bool IsKoblitz
	{
		 get { } //Length: 3
	}

	public virtual bool IsTrinomial
	{
		 get { } //Length: 3
	}

	public virtual int K1
	{
		 get { } //Length: 6
	}

	public virtual int K2
	{
		 get { } //Length: 6
	}

	public virtual int K3
	{
		 get { } //Length: 6
	}

	public virtual int M
	{
		 get { } //Length: 6
	}

	private static SecT571R1Curve() { }

	public SecT571R1Curve() { }

	protected override ECCurve CloneCurve() { }

	protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression) { }

	protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression) { }

	public override ECFieldElement FromBigInteger(BigInteger x) { }

	public override int get_FieldSize() { }

	public override ECPoint get_Infinity() { }

	public override bool get_IsKoblitz() { }

	public virtual bool get_IsTrinomial() { }

	public virtual int get_K1() { }

	public virtual int get_K2() { }

	public virtual int get_K3() { }

	public virtual int get_M() { }

	public override bool SupportsCoordinateSystem(int coord) { }

}
