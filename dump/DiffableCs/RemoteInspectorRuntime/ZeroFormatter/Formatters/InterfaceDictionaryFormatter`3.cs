namespace ZeroFormatter.Formatters;

internal class InterfaceDictionaryFormatter`3
{
	private readonly Formatter<TTypeResolver, KeyValuePair<TKey, TValue>> formatter; //Field offset: 0x0

	public override bool NoUseDirtyTracker
	{
		 get { } //Length: 42
	}

	public InterfaceDictionaryFormatter`3() { }

	public override IDictionary<TKey, TValue> Deserialize(ref byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public override bool get_NoUseDirtyTracker() { }

	public override Nullable<int> GetLength() { }

	public override int Serialize(ref byte[] bytes, int offset, IDictionary<TKey, TValue> value) { }

}
