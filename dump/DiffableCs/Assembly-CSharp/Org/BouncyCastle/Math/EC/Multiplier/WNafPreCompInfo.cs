namespace Org.BouncyCastle.Math.EC.Multiplier;

public class WNafPreCompInfo : PreCompInfo
{
	protected ECPoint[] m_preComp; //Field offset: 0x10
	protected ECPoint[] m_preCompNeg; //Field offset: 0x18
	protected ECPoint m_twice; //Field offset: 0x20

	public virtual ECPoint[] PreComp
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public virtual ECPoint[] PreCompNeg
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public virtual ECPoint Twice
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public WNafPreCompInfo() { }

	public virtual ECPoint[] get_PreComp() { }

	public virtual ECPoint[] get_PreCompNeg() { }

	public virtual ECPoint get_Twice() { }

	public virtual void set_PreComp(ECPoint[] value) { }

	public virtual void set_PreCompNeg(ECPoint[] value) { }

	public virtual void set_Twice(ECPoint value) { }

}
