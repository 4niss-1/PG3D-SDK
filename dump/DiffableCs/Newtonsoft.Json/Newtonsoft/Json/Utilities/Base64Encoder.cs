namespace Newtonsoft.Json.Utilities;

[Nullable(0)]
[NullableContext(1)]
internal class Base64Encoder
{
	private readonly char[] _charsLine; //Field offset: 0x10
	private readonly TextWriter _writer; //Field offset: 0x18
	[Nullable(2)]
	private byte[] _leftOverBytes; //Field offset: 0x20
	private int _leftOverBytesCount; //Field offset: 0x28

	public Base64Encoder(TextWriter writer) { }

	public void Encode(byte[] buffer, int index, int count) { }

	public void Flush() { }

	private bool FulfillFromLeftover(byte[] buffer, int index, ref int count) { }

	private void StoreLeftOverBytes(byte[] buffer, int index, ref int count) { }

	private void ValidateEncode(byte[] buffer, int index, int count) { }

	private void WriteChars(char[] chars, int index, int count) { }

}
