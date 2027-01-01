namespace UnityEngine;

public class AndroidJavaObject : IDisposable
{
	private static bool enableDebugPrints; //Field offset: 0x0
	internal GlobalJavaObjectRef m_jobject; //Field offset: 0x10
	internal GlobalJavaObjectRef m_jclass; //Field offset: 0x18

	private void _AndroidJavaObject(string className, object[] args) { }

	private void _AndroidJavaObject(nint constructorID, object[] args) { }

	protected ReturnType _Call(nint methodID, object[] args) { }

	protected ReturnType _Call(string methodName, object[] args) { }

	protected void _Call(nint methodID, object[] args) { }

	protected void _Call(string methodName, object[] args) { }

	protected ReturnType _CallStatic(nint methodID, object[] args) { }

	protected ReturnType _CallStatic(string methodName, object[] args) { }

	protected void _CallStatic(nint methodID, object[] args) { }

	protected void _CallStatic(string methodName, object[] args) { }

	protected FieldType _Get(nint fieldID) { }

	protected FieldType _Get(string fieldName) { }

	protected nint _GetRawClass() { }

	protected nint _GetRawObject() { }

	protected FieldType _GetStatic(nint fieldID) { }

	protected FieldType _GetStatic(string fieldName) { }

	public AndroidJavaObject(string className, object[] args) { }

	internal AndroidJavaObject() { }

	public AndroidJavaObject(nint jobject) { }

	internal static AndroidJavaClass AndroidJavaClassDeleteLocalRef(nint jclass) { }

	internal static AndroidJavaObject AndroidJavaObjectDeleteLocalRef(nint jobject) { }

	public ReturnType Call(string methodName, object[] args) { }

	public void Call(string methodName, object[] args) { }

	public void CallStatic(string methodName, object[] args) { }

	public ReturnType CallStatic(string methodName, object[] args) { }

	public AndroidJavaObject CloneReference() { }

	protected void DebugPrint(string msg) { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	protected override void Finalize() { }

	internal static ReturnType FromJavaArray(nint jobject) { }

	internal static ReturnType FromJavaArrayDeleteLocalRef(nint jobject) { }

	public FieldType Get(string fieldName) { }

	public nint GetRawClass() { }

	public nint GetRawObject() { }

	public FieldType GetStatic(string fieldName) { }

}
