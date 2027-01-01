namespace Org.BouncyCastle.Math.EC.Multiplier;

public class FixedPointPreCompInfo : PreCompInfo
{
	protected ECPoint[] m_preComp; //Field offset: 0x10
	protected int m_width; //Field offset: 0x18

	public virtual ECPoint[] PreComp
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public virtual int Width
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public FixedPointPreCompInfo() { }

	public virtual ECPoint[] get_PreComp() { }

	public virtual int get_Width() { }

	public virtual void set_PreComp(ECPoint[] value) { }

	public virtual void set_Width(int value) { }

}
