namespace System.Xml;

internal class IncrementalReadDummyDecoder : IncrementalReadDecoder
{

	internal override bool IsFull
	{
		 get { } //Length: 3
	}

	public IncrementalReadDummyDecoder() { }

	internal override int Decode(char[] chars, int startPos, int len) { }

	internal override bool get_IsFull() { }

}
