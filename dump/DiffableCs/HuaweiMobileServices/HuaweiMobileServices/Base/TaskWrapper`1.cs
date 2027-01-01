namespace HuaweiMobileServices.Base;

internal class TaskWrapper`1
{
	private readonly Func<AndroidJavaObject, T> mConverter; //Field offset: 0x0

	public override T Result
	{
		 get { } //Length: 140
	}

	internal TaskWrapper`1(AndroidJavaObject javaObject, Func<AndroidJavaObject, T> func) { }

	public override ITask<T> AddOnSuccessListener(Action<T> onSuccessListener) { }

	public override T get_Result() { }

}
