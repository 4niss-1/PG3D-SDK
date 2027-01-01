namespace Org.BouncyCastle.Math.EC.Endo;

public class GlvTypeBParameters
{
	protected readonly BigInteger m_beta; //Field offset: 0x10
	protected readonly BigInteger m_lambda; //Field offset: 0x18
	protected readonly BigInteger[] m_v1; //Field offset: 0x20
	protected readonly BigInteger[] m_v2; //Field offset: 0x28
	protected readonly BigInteger m_g1; //Field offset: 0x30
	protected readonly BigInteger m_g2; //Field offset: 0x38
	protected readonly int m_bits; //Field offset: 0x40

	public virtual BigInteger Beta
	{
		 get { } //Length: 5
	}

	public virtual int Bits
	{
		 get { } //Length: 4
	}

	public virtual BigInteger G1
	{
		 get { } //Length: 5
	}

	public virtual BigInteger G2
	{
		 get { } //Length: 5
	}

	public virtual BigInteger Lambda
	{
		 get { } //Length: 5
	}

	public virtual BigInteger[] V1
	{
		 get { } //Length: 5
	}

	public virtual BigInteger[] V2
	{
		 get { } //Length: 5
	}

	public GlvTypeBParameters(BigInteger beta, BigInteger lambda, BigInteger[] v1, BigInteger[] v2, BigInteger g1, BigInteger g2, int bits) { }

	public virtual BigInteger get_Beta() { }

	public virtual int get_Bits() { }

	public virtual BigInteger get_G1() { }

	public virtual BigInteger get_G2() { }

	public virtual BigInteger get_Lambda() { }

	public virtual BigInteger[] get_V1() { }

	public virtual BigInteger[] get_V2() { }

}
