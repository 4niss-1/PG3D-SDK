namespace Cysharp.Threading.Tasks;

internal static class AwaiterActions
{
	internal static readonly Action<object> InvokeContinuationDelegate; //Field offset: 0x0

	private static AwaiterActions() { }

	[DebuggerHidden]
	private static void Continuation(object state) { }

}
