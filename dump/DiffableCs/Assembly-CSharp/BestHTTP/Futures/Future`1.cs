namespace BestHTTP.Futures;

public class Future`1 : IFuture<T>
{
	private FutureState _state; //Field offset: 0x0
	private T _value; //Field offset: 0x0
	private Exception _error; //Field offset: 0x0
	private Func<T> _processFunc; //Field offset: 0x0
	private readonly List<FutureValueCallback<T>> _itemCallbacks; //Field offset: 0x0
	private readonly List<FutureValueCallback<T>> _successCallbacks; //Field offset: 0x0
	private readonly List<FutureErrorCallback> _errorCallbacks; //Field offset: 0x0
	private readonly List<FutureCallback<T>> _complationCallbacks; //Field offset: 0x0

	public Exception error
	{
		 get { } //Length: 171
	}

	public FutureState state
	{
		 get { } //Length: 47
	}

	public T value
	{
		 get { } //Length: 325
	}

	public Future`1() { }

	public void Assign(T value) { }

	private void AssignImpl(T value) { }

	public void AssignItem(T value) { }

	public void BeginProcess(T initialItem = null) { }

	private void ClearCallbacks() { }

	public void Fail(Exception error) { }

	private void FailImpl(Exception error) { }

	private void FlushComplationCallbacks() { }

	private void FlushErrorCallbacks() { }

	private void FlushSuccessCallbacks() { }

	public Exception get_error() { }

	public FutureState get_state() { }

	public T get_value() { }

	public IFuture<T> OnComplete(FutureCallback<T> callback) { }

	public IFuture<T> OnError(FutureErrorCallback callback) { }

	public IFuture<T> OnItem(FutureValueCallback<T> callback) { }

	public IFuture<T> OnSuccess(FutureValueCallback<T> callback) { }

	public IFuture<T> Process(Func<T> func) { }

	private void ThreadFunc(object param) { }

}
