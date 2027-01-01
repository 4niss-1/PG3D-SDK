namespace System.Reflection.Internal;

internal abstract class CriticalDisposableObject : CriticalFinalizerObject, IDisposable
{

	protected CriticalDisposableObject() { }

	public void Dispose() { }

	protected override void Finalize() { }

	protected abstract void Release() { }

}
