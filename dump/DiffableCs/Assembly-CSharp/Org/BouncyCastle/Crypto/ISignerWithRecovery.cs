namespace Org.BouncyCastle.Crypto;

public interface ISignerWithRecovery : ISigner
{

	public byte[] GetRecoveredMessage() { }

	public bool HasFullMessage() { }

	public void UpdateWithRecoveredMessage(byte[] signature) { }

}
