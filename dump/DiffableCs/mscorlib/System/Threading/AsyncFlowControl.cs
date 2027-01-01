namespace System.Threading;

public struct AsyncFlowControl : IDisposable
{
	private bool useEC; //Field offset: 0x0
	private ExecutionContext _ec; //Field offset: 0x8
	private Thread _thread; //Field offset: 0x10

	public void Dispose() { }

	public override bool Equals(object obj) { }

	public bool Equals(AsyncFlowControl obj) { }

	public override int GetHashCode() { }

	internal void Setup() { }

	public void Undo() { }

}
