namespace Org.BouncyCastle.Crypto.Tls;

internal class SignerInputBuffer : MemoryStream
{
	private class SigStream : BaseOutputStream
	{
		private readonly ISigner s; //Field offset: 0x30

		internal SigStream(ISigner s) { }

		public override void Write(byte[] buf, int off, int len) { }

		public override void WriteByte(byte b) { }

	}


	public SignerInputBuffer() { }

	internal void UpdateSigner(ISigner s) { }

}
