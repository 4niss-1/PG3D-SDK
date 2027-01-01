namespace Org.BouncyCastle.Math.EC.Custom.Sec;

internal class SecP160R2Curve : AbstractFpCurve
{
	public static readonly BigInteger q; //Field offset: 0x0
	private const int SecP160R2_DEFAULT_COORDS; //Field offset: 0x0
	protected readonly SecP160R2Point m_infinity; //Field offset: 0x50

	public override int FieldSize
	{
		 get { } //Length: 94
	}

	public override ECPoint Infinity
	{
		 get { } //Length: 5
	}

	public virtual BigInteger Q
	{
		 get { } //Length: 78
	}

	private static SecP160R2Curve() { }

	public SecP160R2Curve() { }

	protected override ECCurve CloneCurve() { }

	protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression) { }

	protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression) { }

	public override ECFieldElement FromBigInteger(BigInteger x) { }

	public override int get_FieldSize() { }

	public override ECPoint get_Infinity() { }

	public virtual BigInteger get_Q() { }

	public override bool SupportsCoordinateSystem(int coord) { }

}
