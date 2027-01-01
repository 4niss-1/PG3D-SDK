namespace ZeroFormatter.Comparers;

internal class ErrorEqualityComparer`1 : IEqualityComparer<T>, IErrorEqualityComparer
{
	private readonly Exception exception; //Field offset: 0x0

	public ErrorEqualityComparer`1() { }

	public bool Equals(T x, T y) { }

	public int GetHashCode(T obj) { }

}
