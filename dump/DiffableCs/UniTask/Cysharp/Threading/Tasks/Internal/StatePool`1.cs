namespace Cysharp.Threading.Tasks.Internal;

internal static class StatePool`1
{
	private static readonly ConcurrentQueue<StateTuple<T1>> queue; //Field offset: 0x0

	private static StatePool`1() { }

	public static StateTuple<T1> Create(T1 item1) { }

	public static void Return(StateTuple<T1> tuple) { }

}
