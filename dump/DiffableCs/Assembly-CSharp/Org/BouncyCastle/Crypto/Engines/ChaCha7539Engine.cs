namespace Org.BouncyCastle.Crypto.Engines;

public class ChaCha7539Engine : Salsa20Engine
{

	public override string AlgorithmName
	{
		 get { } //Length: 71
	}

	protected override int NonceSize
	{
		 get { } //Length: 6
	}

	public ChaCha7539Engine() { }

	protected override void AdvanceCounter() { }

	protected override void GenerateKeyStream(byte[] output) { }

	public override string get_AlgorithmName() { }

	protected override int get_NonceSize() { }

	protected override void ResetCounter() { }

	protected override void SetKey(byte[] keyBytes, byte[] ivBytes) { }

}
