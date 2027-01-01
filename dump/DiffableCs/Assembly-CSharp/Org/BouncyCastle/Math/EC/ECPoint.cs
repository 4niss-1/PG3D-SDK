namespace Org.BouncyCastle.Math.EC;

public abstract class ECPoint
{
	protected static ECFieldElement[] EMPTY_ZS; //Field offset: 0x0
	protected internal readonly ECCurve m_curve; //Field offset: 0x10
	protected internal readonly ECFieldElement m_x; //Field offset: 0x18
	protected internal readonly ECFieldElement m_y; //Field offset: 0x20
	protected internal readonly ECFieldElement[] m_zs; //Field offset: 0x28
	protected internal readonly bool m_withCompression; //Field offset: 0x30
	protected internal IDictionary m_preCompTable; //Field offset: 0x38

	public virtual ECFieldElement AffineXCoord
	{
		 get { } //Length: 56
	}

	public virtual ECFieldElement AffineYCoord
	{
		 get { } //Length: 56
	}

	protected internal abstract bool CompressionYTilde
	{
		 get { } //Length: 0
	}

	public virtual ECCurve Curve
	{
		 get { } //Length: 5
	}

	protected virtual int CurveCoordinateSystem
	{
		 get { } //Length: 34
	}

	public bool IsCompressed
	{
		 get { } //Length: 5
	}

	public bool IsInfinity
	{
		 get { } //Length: 19
	}

	protected internal ECFieldElement RawXCoord
	{
		 get { } //Length: 5
	}

	protected internal ECFieldElement RawYCoord
	{
		 get { } //Length: 5
	}

	protected internal ECFieldElement[] RawZCoords
	{
		 get { } //Length: 5
	}

	[Obsolete("Use AffineXCoord, or Normalize() and XCoord, instead")]
	public virtual ECFieldElement X
	{
		 get { } //Length: 60
	}

	public virtual ECFieldElement XCoord
	{
		 get { } //Length: 5
	}

	[Obsolete("Use AffineYCoord, or Normalize() and YCoord, instead")]
	public virtual ECFieldElement Y
	{
		 get { } //Length: 60
	}

	public virtual ECFieldElement YCoord
	{
		 get { } //Length: 5
	}

	private static ECPoint() { }

	protected ECPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression) { }

	internal ECPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression) { }

	public abstract ECPoint Add(ECPoint b) { }

	protected virtual void CheckNormalized() { }

	protected virtual ECPoint CreateScaledPoint(ECFieldElement sx, ECFieldElement sy) { }

	protected abstract ECPoint Detach() { }

	public override bool Equals(object obj) { }

	public virtual bool Equals(ECPoint other) { }

	public virtual ECFieldElement get_AffineXCoord() { }

	public virtual ECFieldElement get_AffineYCoord() { }

	protected internal abstract bool get_CompressionYTilde() { }

	public virtual ECCurve get_Curve() { }

	protected virtual int get_CurveCoordinateSystem() { }

	public bool get_IsCompressed() { }

	public bool get_IsInfinity() { }

	protected internal ECFieldElement get_RawXCoord() { }

	protected internal ECFieldElement get_RawYCoord() { }

	protected internal ECFieldElement[] get_RawZCoords() { }

	public virtual ECFieldElement get_X() { }

	public virtual ECFieldElement get_XCoord() { }

	public virtual ECFieldElement get_Y() { }

	public virtual ECFieldElement get_YCoord() { }

	public ECPoint GetDetachedPoint() { }

	public abstract byte[] GetEncoded(bool compressed) { }

	public virtual byte[] GetEncoded() { }

	public override int GetHashCode() { }

	protected static ECFieldElement[] GetInitialZCoords(ECCurve curve) { }

	public virtual ECFieldElement GetZCoord(int index) { }

	public virtual ECFieldElement[] GetZCoords() { }

	public virtual bool IsNormalized() { }

	public bool IsValid() { }

	public abstract ECPoint Multiply(BigInteger b) { }

	public abstract ECPoint Negate() { }

	public virtual ECPoint Normalize() { }

	internal virtual ECPoint Normalize(ECFieldElement zInv) { }

	protected internal bool SatisfiesCofactor() { }

	protected abstract bool SatisfiesCurveEquation() { }

	public virtual ECPoint ScaleX(ECFieldElement scale) { }

	public virtual ECPoint ScaleY(ECFieldElement scale) { }

	public abstract ECPoint Subtract(ECPoint b) { }

	public virtual ECPoint ThreeTimes() { }

	public virtual ECPoint TimesPow2(int e) { }

	public override string ToString() { }

	public abstract ECPoint Twice() { }

	public virtual ECPoint TwicePlus(ECPoint b) { }

}
