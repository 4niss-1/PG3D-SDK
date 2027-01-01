namespace Org.BouncyCastle.Crypto.Operators;

internal class VerifierCalculator : IStreamCalculator
{
	private readonly ISigner sig; //Field offset: 0x10
	private readonly Stream stream; //Field offset: 0x18

	public Stream Stream
	{
		 get { } //Length: 5
	}

	internal VerifierCalculator(ISigner sig) { }

	public Stream get_Stream() { }

	public object GetResult() { }

}
