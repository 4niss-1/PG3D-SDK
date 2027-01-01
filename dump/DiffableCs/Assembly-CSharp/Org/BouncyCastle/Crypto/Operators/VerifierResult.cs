namespace Org.BouncyCastle.Crypto.Operators;

internal class VerifierResult : IVerifier
{
	private readonly ISigner sig; //Field offset: 0x10

	internal VerifierResult(ISigner sig) { }

	public bool IsVerified(byte[] signature) { }

	public bool IsVerified(byte[] signature, int off, int length) { }

}
