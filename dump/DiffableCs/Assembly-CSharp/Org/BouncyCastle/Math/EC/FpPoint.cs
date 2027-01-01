namespace Org.BouncyCastle.Math.EC;

public class FpPoint : AbstractFpPoint
{

	public FpPoint(ECCurve curve, ECFieldElement x, ECFieldElement y) { }

	public FpPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression) { }

	internal FpPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression) { }

	public override ECPoint Add(ECPoint b) { }

	protected virtual ECFieldElement CalculateJacobianModifiedW(ECFieldElement Z, ECFieldElement ZSquared) { }

	protected override ECPoint Detach() { }

	protected virtual ECFieldElement DoubleProductFromSquares(ECFieldElement a, ECFieldElement b, ECFieldElement aSquared, ECFieldElement bSquared) { }

	protected virtual ECFieldElement Eight(ECFieldElement x) { }

	protected virtual ECFieldElement Four(ECFieldElement x) { }

	protected virtual ECFieldElement GetJacobianModifiedW() { }

	public override ECFieldElement GetZCoord(int index) { }

	public override ECPoint Negate() { }

	protected virtual ECFieldElement Three(ECFieldElement x) { }

	public override ECPoint ThreeTimes() { }

	public override ECPoint TimesPow2(int e) { }

	public override ECPoint Twice() { }

	protected virtual FpPoint TwiceJacobianModified(bool calculateW) { }

	public override ECPoint TwicePlus(ECPoint b) { }

	protected virtual ECFieldElement Two(ECFieldElement x) { }

}
