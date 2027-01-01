namespace HuaweiMobileServices.Base;

internal abstract class AbstractTask`1 : JavaObjectWrapper, ITask<T>
{

	public bool Canceled
	{
		 get { } //Length: 113
	}

	public bool Complete
	{
		 get { } //Length: 113
	}

	public Exception Exception
	{
		 get { } //Length: 159
	}

	public abstract T Result
	{
		 get { } //Length: 0
	}

	public bool Successful
	{
		 get { } //Length: 113
	}

	public AbstractTask`1(AndroidJavaObject javaObject) { }

	public ITask<T> AddOnFailureListener(Action<HMSException> onFailureListener) { }

	public abstract ITask<T> AddOnSuccessListener(Action<T> onSuccessListener) { }

	public Task<T> Async() { }

	public bool get_Canceled() { }

	public bool get_Complete() { }

	public Exception get_Exception() { }

	public abstract T get_Result() { }

	public bool get_Successful() { }

}
