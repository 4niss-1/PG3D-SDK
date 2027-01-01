namespace System.Threading;

public sealed class AsyncLocal`1 : IAsyncLocal
{
	private readonly Action<AsyncLocalValueChangedArgs<T>> m_valueChangedHandler; //Field offset: 0x0

	public T Value
	{
		 get { } //Length: 165
		 set { } //Length: 110
	}

	public AsyncLocal`1() { }

	public T get_Value() { }

	public void set_Value(T value) { }

	private void System.Threading.IAsyncLocal.OnValueChanged(object previousValueObj, object currentValueObj, bool contextChanged) { }

}
