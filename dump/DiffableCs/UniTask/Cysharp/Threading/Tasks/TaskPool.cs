namespace Cysharp.Threading.Tasks;

public static class TaskPool
{
	internal static int MaxPoolSize; //Field offset: 0x0
	private static Dictionary<Type, Func<int>> sizes; //Field offset: 0x8

	private static TaskPool() { }

	public static void RegisterSizeGetter(Type type, Func<int> getSize) { }

}
