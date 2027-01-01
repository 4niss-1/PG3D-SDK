namespace Org.BouncyCastle.Crypto.Engines;

public class ChaChaEngine : Salsa20Engine
{

	public override string AlgorithmName
	{
		 get { } //Length: 71
	}

	public ChaChaEngine() { }

	public ChaChaEngine(int rounds) { }

	protected override void AdvanceCounter() { }

	internal static void ChachaCore(int rounds, uint[] input, uint[] x) { }

	protected override void GenerateKeyStream(byte[] output) { }

	public override string get_AlgorithmName() { }

	protected override void ResetCounter() { }

	protected override void SetKey(byte[] keyBytes, byte[] ivBytes) { }

}
