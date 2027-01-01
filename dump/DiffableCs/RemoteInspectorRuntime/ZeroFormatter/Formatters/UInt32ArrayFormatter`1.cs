namespace ZeroFormatter.Formatters;

internal class UInt32ArrayFormatter`1
{

	public override bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public UInt32ArrayFormatter`1() { }

	public override uint[] Deserialize(ref byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public override bool get_NoUseDirtyTracker() { }

	public override Nullable<int> GetLength() { }

	public override int Serialize(ref byte[] bytes, int offset, uint[] value) { }

}
