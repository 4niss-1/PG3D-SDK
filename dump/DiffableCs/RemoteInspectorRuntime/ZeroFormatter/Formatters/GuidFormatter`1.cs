namespace ZeroFormatter.Formatters;

internal class GuidFormatter`1
{

	public override bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public GuidFormatter`1() { }

	public override Guid Deserialize(ref byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public override bool get_NoUseDirtyTracker() { }

	public override Nullable<int> GetLength() { }

	public override int Serialize(ref byte[] bytes, int offset, Guid value) { }

}
