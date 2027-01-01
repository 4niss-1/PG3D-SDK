namespace Mono.Math.Prime.Generator;

internal abstract class PrimeGeneratorBase
{

	public virtual ConfidenceFactor Confidence
	{
		 get { } //Length: 6
	}

	public virtual PrimalityTest PrimalityTest
	{
		 get { } //Length: 308
	}

	public virtual int TrialDivisionBounds
	{
		 get { } //Length: 6
	}

	protected PrimeGeneratorBase() { }

	public abstract BigInteger GenerateNewPrime(int bits) { }

	public virtual ConfidenceFactor get_Confidence() { }

	public virtual PrimalityTest get_PrimalityTest() { }

	public virtual int get_TrialDivisionBounds() { }

}
