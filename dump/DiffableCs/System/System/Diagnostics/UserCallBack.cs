namespace System.Diagnostics;

internal delegate UserCallBack
{

	public UserCallBack(object object, nint method) { }

	public virtual void Invoke(string data) { }

}
