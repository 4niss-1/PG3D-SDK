namespace HuaweiMobileServices.Utils;

public abstract class JavaObjectWrapper
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private AndroidJavaObject <JavaObject>k__BackingField; //Field offset: 0x10

	protected internal virtual AndroidJavaObject JavaObject
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public JavaObjectWrapper(AndroidJavaObject javaObject) { }

	protected internal JavaObjectWrapper(string javaObjectCanonicalName, object[] args) { }

	protected internal T Call(string methodName, object[] args) { }

	protected internal void Call(string methodName, object[] args) { }

	protected internal bool CallAsBool(string methodName, object[] args) { }

	protected internal IList<int> CallAsIntList(string methodName, object[] args) { }

	protected internal string CallAsString(string methodName, object[] args) { }

	protected internal string[] CallAsStringArray(string methodName, object[] args) { }

	protected internal string CallAsUriString(string methodName, object[] args) { }

	protected internal T CallAsWrapper(string methodName, object[] args) { }

	protected internal T[] CallAsWrapperArray(string methodName, object[] args) { }

	protected internal IList<T> CallAsWrapperList(string methodName, object[] args) { }

	protected internal void CallOnMainThread(Action action) { }

	protected internal void CallStatic(string methodName, object[] args) { }

	protected internal T CallStatic(string methodName, object[] args) { }

	protected internal IList<T> CallStaticAsWrapperList(string methodName, object[] args) { }

	protected internal void Get(string methodName) { }

	[CompilerGenerated]
	protected internal virtual AndroidJavaObject get_JavaObject() { }

	protected internal void GetStatic(string methodName) { }

	[CompilerGenerated]
	protected internal virtual void set_JavaObject(AndroidJavaObject value) { }

}
