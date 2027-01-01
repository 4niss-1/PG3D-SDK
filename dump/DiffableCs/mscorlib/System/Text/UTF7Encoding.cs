namespace System.Text;

public class UTF7Encoding : Encoding
{
	private sealed class Decoder : DecoderNLS
	{
		internal int bits; //Field offset: 0x30
		internal int bitCount; //Field offset: 0x34
		internal bool firstByte; //Field offset: 0x38

		internal override bool HasState
		{
			 get { } //Length: 8
		}

		public Decoder(UTF7Encoding encoding) { }

		internal override bool get_HasState() { }

		public override void Reset() { }

	}

	private sealed class DecoderUTF7Fallback : DecoderFallback
	{

		public override int MaxCharCount
		{
			 get { } //Length: 6
		}

		public DecoderUTF7Fallback() { }

		public override DecoderFallbackBuffer CreateFallbackBuffer() { }

		public override bool Equals(object value) { }

		public override int get_MaxCharCount() { }

		public override int GetHashCode() { }

	}

	private sealed class DecoderUTF7FallbackBuffer : DecoderFallbackBuffer
	{
		private char cFallback; //Field offset: 0x20
		private int iCount; //Field offset: 0x24
		private int iSize; //Field offset: 0x28

		public override int Remaining
		{
			 get { } //Length: 13
		}

		public DecoderUTF7FallbackBuffer(DecoderUTF7Fallback fallback) { }

		public override bool Fallback(byte[] bytesUnknown, int index) { }

		public override int get_Remaining() { }

		public override char GetNextChar() { }

		internal override int InternalFallback(byte[] bytes, byte* pBytes) { }

		public override void Reset() { }

	}

	private sealed class Encoder : EncoderNLS
	{
		internal int bits; //Field offset: 0x38
		internal int bitCount; //Field offset: 0x3C

		internal override bool HasState
		{
			 get { } //Length: 17
		}

		public Encoder(UTF7Encoding encoding) { }

		internal override bool get_HasState() { }

		public override void Reset() { }

	}

	internal static readonly UTF7Encoding s_default; //Field offset: 0x0
	private byte[] _base64Bytes; //Field offset: 0x38
	private sbyte[] _base64Values; //Field offset: 0x40
	private bool[] _directEncode; //Field offset: 0x48
	private bool _allowOptionals; //Field offset: 0x50

	private static UTF7Encoding() { }

	public UTF7Encoding() { }

	public UTF7Encoding(bool allowOptionals) { }

	public override bool Equals(object value) { }

	public override int GetByteCount(char[] chars, int index, int count) { }

	public override int GetByteCount(string s) { }

	[CLSCompliant(False)]
	public override int GetByteCount(char* chars, int count) { }

	internal override int GetByteCount(char* chars, int count, EncoderNLS baseEncoder) { }

	internal override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, EncoderNLS baseEncoder) { }

	public override int GetBytes(string s, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	[CLSCompliant(False)]
	public override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount) { }

	[CLSCompliant(False)]
	public override int GetCharCount(byte* bytes, int count) { }

	internal override int GetCharCount(byte* bytes, int count, DecoderNLS baseDecoder) { }

	public override int GetCharCount(byte[] bytes, int index, int count) { }

	[CLSCompliant(False)]
	public override int GetChars(byte* bytes, int byteCount, char* chars, int charCount) { }

	internal override int GetChars(byte* bytes, int byteCount, char* chars, int charCount, DecoderNLS baseDecoder) { }

	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex) { }

	public override Decoder GetDecoder() { }

	public override Encoder GetEncoder() { }

	public override int GetHashCode() { }

	public override int GetMaxByteCount(int charCount) { }

	public override int GetMaxCharCount(int byteCount) { }

	public override string GetString(byte[] bytes, int index, int count) { }

	private void MakeTables() { }

	internal override void SetDefaultFallbacks() { }

}
