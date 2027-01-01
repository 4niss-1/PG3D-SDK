namespace System.Text;

public sealed class EncoderReplacementFallback : EncoderFallback, ISerializable
{
	private string _strDefault; //Field offset: 0x10

	public string DefaultString
	{
		 get { } //Length: 5
	}

	public override int MaxCharCount
	{
		 get { } //Length: 26
	}

	public EncoderReplacementFallback() { }

	internal EncoderReplacementFallback(SerializationInfo info, StreamingContext context) { }

	public EncoderReplacementFallback(string replacement) { }

	public override EncoderFallbackBuffer CreateFallbackBuffer() { }

	public override bool Equals(object value) { }

	public string get_DefaultString() { }

	public override int get_MaxCharCount() { }

	public override int GetHashCode() { }

	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

}
