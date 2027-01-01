namespace ZeroFormatter;

internal struct KeyTuple`1 : IKeyTuple
{
	private T1 item1; //Field offset: 0x0

	public T1 Item1
	{
		 get { } //Length: 205
	}

	public KeyTuple`1(T1 item1) { }

	public T1 get_Item1() { }

	public override string ToString() { }

	private string ZeroFormatter.IKeyTuple.ToString() { }

}
