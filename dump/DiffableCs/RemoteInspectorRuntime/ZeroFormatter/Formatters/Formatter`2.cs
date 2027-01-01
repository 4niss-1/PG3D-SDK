namespace ZeroFormatter.Formatters;

internal abstract class Formatter`2 : IFormatter
{
	private static Formatter<TTypeResolver, T> defaultFormatter; //Field offset: 0x0

	public static Formatter<TTypeResolver, T> Default
	{
		 get { } //Length: 153
		private set { } //Length: 594
	}

	public virtual bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	private static Formatter`2() { }

	[Preserve]
	public Formatter`2() { }

	public abstract T Deserialize(ref byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public static Formatter<TTypeResolver, T> get_Default() { }

	public virtual bool get_NoUseDirtyTracker() { }

	public abstract Nullable<int> GetLength() { }

	public static void Register(Formatter<TTypeResolver, T> formatter) { }

	public abstract int Serialize(ref byte[] bytes, int offset, T value) { }

	private static void set_Default(Formatter<TTypeResolver, T> value) { }

}
