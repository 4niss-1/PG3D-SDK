namespace Newtonsoft.Json.Linq;

[DefaultMember("Item")]
[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
public struct JEnumerable`1 : IEnumerable<T>, IEnumerable, IEquatable<JEnumerable<T>>
{
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public static readonly JEnumerable<T> Empty; //Field offset: 0x0
	private readonly IEnumerable<T> _enumerable; //Field offset: 0x0

	private static JEnumerable`1() { }

	public JEnumerable`1(IEnumerable<T> enumerable) { }

	public bool Equals(JEnumerable<T> other) { }

	[NullableContext(2)]
	public override bool Equals(object obj) { }

	public IEnumerator<T> GetEnumerator() { }

	public override int GetHashCode() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}
