namespace UnityEngine;

[NativeConditional("PLATFORM_ANDROID")]
[NativeHeader("Modules/AndroidJNI/Public/AndroidJNIBindingsHelpers.h")]
[StaticAccessor("AndroidJNIBindingsHelpers", StaticAccessorType::DoubleColon (2))]
[UsedByNativeCode]
public static class AndroidJNIHelper
{

	public static nint Box(bool value) { }

	private static nint Box(jvalue val, string boxedClass, string signature) { }

	public static nint Box(int value) { }

	public static ArrayType ConvertFromJNIArray(nint array) { }

	public static nint CreateJavaProxy(AndroidJavaProxy proxy) { }

	public static nint CreateJavaRunnable(AndroidJavaRunnable jrunnable) { }

	public static jvalue[] CreateJNIArgArray(object[] args) { }

	public static void CreateJNIArgArray(object[] args, Span<jvalue> jniArgs) { }

	public static void DeleteJNIArgArray(object[] args, Span<jvalue> jniArgs) { }

	public static nint GetConstructorID(nint jclass, object[] args) { }

	public static nint GetConstructorID(nint javaClass, string signature) { }

	public static nint GetFieldID(nint jclass, string fieldName, bool isStatic) { }

	public static nint GetFieldID(nint javaClass, string fieldName, string signature, bool isStatic) { }

	public static nint GetMethodID(nint jclass, string methodName, object[] args, bool isStatic) { }

	public static nint GetMethodID(nint javaClass, string methodName, string signature, bool isStatic) { }

	public static nint GetMethodID(nint jclass, string methodName, object[] args, bool isStatic) { }

	public static nint GetMethodID(nint javaClass, string methodName, string signature) { }

}
