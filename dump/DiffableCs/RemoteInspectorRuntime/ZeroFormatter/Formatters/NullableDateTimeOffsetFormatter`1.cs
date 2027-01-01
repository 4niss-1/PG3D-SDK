namespace ZeroFormatter.Formatters;

internal class NullableDateTimeOffsetFormatter`1
{

	public override bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public NullableDateTimeOffsetFormatter`1() { }

	public override Nullable<DateTimeOffset> Deserialize(ref byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public override bool get_NoUseDirtyTracker() { }

	public override Nullable<int> GetLength() { }

	public override int Serialize(ref byte[] bytes, int offset, Nullable<DateTimeOffset> value) { }

}
