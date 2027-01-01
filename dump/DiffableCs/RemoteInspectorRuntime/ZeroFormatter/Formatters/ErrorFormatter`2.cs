namespace ZeroFormatter.Formatters;

internal class ErrorFormatter`2 : IErrorFormatter
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<TTypeResolver, T> <>9; //Field offset: 0x0
		public static Func<Type, string> <>9__1_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal string <.ctor>b__1_0(Type x) { }

	}

	private readonly InvalidOperationException exception; //Field offset: 0x0

	public ErrorFormatter`2() { }

	public ErrorFormatter`2(Exception ex) { }

	public ErrorFormatter`2(InvalidOperationException exception) { }

	public override T Deserialize(ref byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public InvalidOperationException GetException() { }

	public override Nullable<int> GetLength() { }

	public override int Serialize(ref byte[] bytes, int offset, T value) { }

}
