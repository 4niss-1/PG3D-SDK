namespace Org.BouncyCastle.Crypto.Operators;

internal class SigCalculator : IStreamCalculator
{
	private readonly ISigner sig; //Field offset: 0x10
	private readonly Stream stream; //Field offset: 0x18

	public Stream Stream
	{
		 get { } //Length: 5
	}

	internal SigCalculator(ISigner sig) { }

	public Stream get_Stream() { }

	public object GetResult() { }

}
