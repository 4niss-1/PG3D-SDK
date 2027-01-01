namespace Org.BouncyCastle.Math.EC;

public abstract class ECCurve
{
	public class Config
	{
		protected ECCurve outer; //Field offset: 0x10
		protected int coord; //Field offset: 0x18
		protected ECEndomorphism endomorphism; //Field offset: 0x20
		protected ECMultiplier multiplier; //Field offset: 0x28

		internal Config(ECCurve outer, int coord, ECEndomorphism endomorphism, ECMultiplier multiplier) { }

		public ECCurve Create() { }

		public Config SetCoordinateSystem(int coord) { }

		public Config SetEndomorphism(ECEndomorphism endomorphism) { }

		public Config SetMultiplier(ECMultiplier multiplier) { }

	}

	public const int COORD_AFFINE; //Field offset: 0x0
	public const int COORD_HOMOGENEOUS; //Field offset: 0x0
	public const int COORD_JACOBIAN; //Field offset: 0x0
	public const int COORD_JACOBIAN_CHUDNOVSKY; //Field offset: 0x0
	public const int COORD_JACOBIAN_MODIFIED; //Field offset: 0x0
	public const int COORD_LAMBDA_AFFINE; //Field offset: 0x0
	public const int COORD_LAMBDA_PROJECTIVE; //Field offset: 0x0
	public const int COORD_SKEWED; //Field offset: 0x0
	protected readonly IFiniteField m_field; //Field offset: 0x10
	protected ECFieldElement m_a; //Field offset: 0x18
	protected ECFieldElement m_b; //Field offset: 0x20
	protected BigInteger m_order; //Field offset: 0x28
	protected BigInteger m_cofactor; //Field offset: 0x30
	protected int m_coord; //Field offset: 0x38
	protected ECEndomorphism m_endomorphism; //Field offset: 0x40
	protected ECMultiplier m_multiplier; //Field offset: 0x48

	public virtual ECFieldElement A
	{
		 get { } //Length: 5
	}

	public virtual ECFieldElement B
	{
		 get { } //Length: 5
	}

	public virtual BigInteger Cofactor
	{
		 get { } //Length: 5
	}

	public virtual int CoordinateSystem
	{
		 get { } //Length: 4
	}

	public virtual IFiniteField Field
	{
		 get { } //Length: 5
	}

	public abstract int FieldSize
	{
		 get { } //Length: 0
	}

	public abstract ECPoint Infinity
	{
		 get { } //Length: 0
	}

	public virtual BigInteger Order
	{
		 get { } //Length: 5
	}

	protected ECCurve(IFiniteField field) { }

	protected virtual void CheckPoint(ECPoint point) { }

	protected virtual void CheckPoints(ECPoint[] points) { }

	protected virtual void CheckPoints(ECPoint[] points, int off, int len) { }

	protected abstract ECCurve CloneCurve() { }

	public virtual Config Configure() { }

	protected virtual ECMultiplier CreateDefaultMultiplier() { }

	public virtual ECPoint CreatePoint(BigInteger x, BigInteger y) { }

	public virtual ECPoint CreatePoint(BigInteger x, BigInteger y, bool withCompression) { }

	protected internal abstract ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression) { }

	protected internal abstract ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression) { }

	public virtual ECPoint DecodePoint(byte[] encoded) { }

	protected abstract ECPoint DecompressPoint(int yTilde, BigInteger X1) { }

	public virtual bool Equals(ECCurve other) { }

	public override bool Equals(object obj) { }

	public abstract ECFieldElement FromBigInteger(BigInteger x) { }

	public virtual ECFieldElement get_A() { }

	public virtual ECFieldElement get_B() { }

	public virtual BigInteger get_Cofactor() { }

	public virtual int get_CoordinateSystem() { }

	public virtual IFiniteField get_Field() { }

	public abstract int get_FieldSize() { }

	public abstract ECPoint get_Infinity() { }

	public virtual BigInteger get_Order() { }

	public static int[] GetAllCoordinateSystems() { }

	public virtual ECEndomorphism GetEndomorphism() { }

	public override int GetHashCode() { }

	public virtual ECMultiplier GetMultiplier() { }

	public virtual PreCompInfo GetPreCompInfo(ECPoint point, string name) { }

	public virtual ECPoint ImportPoint(ECPoint p) { }

	public abstract bool IsValidFieldElement(BigInteger x) { }

	public virtual void NormalizeAll(ECPoint[] points, int off, int len, ECFieldElement iso) { }

	public virtual void NormalizeAll(ECPoint[] points) { }

	public virtual void SetPreCompInfo(ECPoint point, string name, PreCompInfo preCompInfo) { }

	public virtual bool SupportsCoordinateSystem(int coord) { }

	public virtual ECPoint ValidatePoint(BigInteger x, BigInteger y, bool withCompression) { }

	public virtual ECPoint ValidatePoint(BigInteger x, BigInteger y) { }

}
