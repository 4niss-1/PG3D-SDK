namespace ZeroFormatter.Comparers;

internal class NullableEqualityComparer`1 : IEqualityComparer<Nullable<T>>
{
	private readonly IEqualityComparer<T> innerComparer; //Field offset: 0x0

	public NullableEqualityComparer`1() { }

	public bool Equals(Nullable<T> x, Nullable<T> y) { }

	public int GetHashCode(Nullable<T> obj) { }

}
