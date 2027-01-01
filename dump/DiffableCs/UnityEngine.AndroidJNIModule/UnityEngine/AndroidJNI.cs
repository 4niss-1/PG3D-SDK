namespace UnityEngine;

[NativeConditional("PLATFORM_ANDROID")]
[NativeHeader("Modules/AndroidJNI/Public/AndroidJNIBindingsHelpers.h")]
[StaticAccessor("AndroidJNIBindingsHelpers", StaticAccessorType::DoubleColon (2))]
public static class AndroidJNI
{
	private struct JStringBinding : IDisposable
	{
		private nint javaString; //Field offset: 0x0
		private nint chars; //Field offset: 0x8
		private int length; //Field offset: 0x10
		private bool ownsRef; //Field offset: 0x14

		public void Dispose() { }

		public override string ToString() { }

	}


	[ThreadSafe]
	public static int AttachCurrentThread() { }

	public static bool CallBooleanMethod(nint obj, nint methodID, Span<jvalue> args) { }

	[ThreadSafe]
	public static bool CallBooleanMethodUnsafe(nint obj, nint methodID, jvalue* args) { }

	public static char CallCharMethod(nint obj, nint methodID, Span<jvalue> args) { }

	[ThreadSafe]
	public static char CallCharMethodUnsafe(nint obj, nint methodID, jvalue* args) { }

	public static double CallDoubleMethod(nint obj, nint methodID, Span<jvalue> args) { }

	[ThreadSafe]
	public static double CallDoubleMethodUnsafe(nint obj, nint methodID, jvalue* args) { }

	public static float CallFloatMethod(nint obj, nint methodID, Span<jvalue> args) { }

	[ThreadSafe]
	public static float CallFloatMethodUnsafe(nint obj, nint methodID, jvalue* args) { }

	public static int CallIntMethod(nint obj, nint methodID, Span<jvalue> args) { }

	[ThreadSafe]
	public static int CallIntMethodUnsafe(nint obj, nint methodID, jvalue* args) { }

	public static long CallLongMethod(nint obj, nint methodID, Span<jvalue> args) { }

	[ThreadSafe]
	public static long CallLongMethodUnsafe(nint obj, nint methodID, jvalue* args) { }

	public static nint CallObjectMethod(nint obj, nint methodID, jvalue[] args) { }

	public static nint CallObjectMethod(nint obj, nint methodID, Span<jvalue> args) { }

	[ThreadSafe]
	public static nint CallObjectMethodUnsafe(nint obj, nint methodID, jvalue* args) { }

	public static sbyte CallSByteMethod(nint obj, nint methodID, Span<jvalue> args) { }

	[ThreadSafe]
	public static sbyte CallSByteMethodUnsafe(nint obj, nint methodID, jvalue* args) { }

	public static short CallShortMethod(nint obj, nint methodID, Span<jvalue> args) { }

	[ThreadSafe]
	public static short CallShortMethodUnsafe(nint obj, nint methodID, jvalue* args) { }

	public static bool CallStaticBooleanMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	[ThreadSafe]
	public static bool CallStaticBooleanMethodUnsafe(nint clazz, nint methodID, jvalue* args) { }

	public static char CallStaticCharMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	[ThreadSafe]
	public static char CallStaticCharMethodUnsafe(nint clazz, nint methodID, jvalue* args) { }

	public static double CallStaticDoubleMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	[ThreadSafe]
	public static double CallStaticDoubleMethodUnsafe(nint clazz, nint methodID, jvalue* args) { }

	public static float CallStaticFloatMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	[ThreadSafe]
	public static float CallStaticFloatMethodUnsafe(nint clazz, nint methodID, jvalue* args) { }

	public static int CallStaticIntMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	[ThreadSafe]
	public static int CallStaticIntMethodUnsafe(nint clazz, nint methodID, jvalue* args) { }

	public static long CallStaticLongMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	[ThreadSafe]
	public static long CallStaticLongMethodUnsafe(nint clazz, nint methodID, jvalue* args) { }

	public static nint CallStaticObjectMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	[ThreadSafe]
	public static nint CallStaticObjectMethodUnsafe(nint clazz, nint methodID, jvalue* args) { }

	public static sbyte CallStaticSByteMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	[ThreadSafe]
	public static sbyte CallStaticSByteMethodUnsafe(nint clazz, nint methodID, jvalue* args) { }

	public static short CallStaticShortMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	[ThreadSafe]
	public static short CallStaticShortMethodUnsafe(nint clazz, nint methodID, jvalue* args) { }

	public static string CallStaticStringMethod(nint clazz, nint methodID, jvalue[] args) { }

	public static string CallStaticStringMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	public static string CallStaticStringMethodUnsafe(nint clazz, nint methodID, jvalue* args) { }

	[ThreadSafe]
	private static JStringBinding CallStaticStringMethodUnsafeInternal(nint clazz, nint methodID, jvalue* args) { }

	private static void CallStaticStringMethodUnsafeInternal_Injected(nint clazz, nint methodID, jvalue* args, out JStringBinding ret) { }

	public static void CallStaticVoidMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	[ThreadSafe]
	public static void CallStaticVoidMethodUnsafe(nint clazz, nint methodID, jvalue* args) { }

	public static string CallStringMethod(nint obj, nint methodID, Span<jvalue> args) { }

	public static string CallStringMethod(nint obj, nint methodID, jvalue[] args) { }

	public static string CallStringMethodUnsafe(nint obj, nint methodID, jvalue* args) { }

	[ThreadSafe]
	private static JStringBinding CallStringMethodUnsafeInternal(nint obj, nint methodID, jvalue* args) { }

	private static void CallStringMethodUnsafeInternal_Injected(nint obj, nint methodID, jvalue* args, out JStringBinding ret) { }

	public static void CallVoidMethod(nint obj, nint methodID, Span<jvalue> args) { }

	[ThreadSafe]
	public static void CallVoidMethodUnsafe(nint obj, nint methodID, jvalue* args) { }

	[ThreadSafe]
	private static nint ConvertToBooleanArray(bool[] array) { }

	private static nint ConvertToBooleanArray_Injected(ref ManagedSpanWrapper array) { }

	[ThreadSafe]
	public static void DeleteLocalRef(nint obj) { }

	[ThreadSafe]
	public static void DeleteWeakGlobalRef(nint obj) { }

	[ThreadSafe]
	public static int DetachCurrentThread() { }

	[ThreadSafe]
	public static void ExceptionClear() { }

	[ThreadSafe]
	public static nint ExceptionOccurred() { }

	[ThreadSafe]
	public static nint FindClass(string name) { }

	private static nint FindClass_Injected(ref ManagedSpanWrapper name) { }

	[ThreadSafe]
	public static bool[] FromBooleanArray(nint array) { }

	private static void FromBooleanArray_Injected(nint array, out BlittableArrayWrapper ret) { }

	[Obsolete("AndroidJNI.FromByteArray is obsolete. Use AndroidJNI.FromSByteArray method instead")]
	[ThreadSafe]
	public static byte[] FromByteArray(nint array) { }

	private static void FromByteArray_Injected(nint array, out BlittableArrayWrapper ret) { }

	[ThreadSafe]
	public static char[] FromCharArray(nint array) { }

	[ThreadSafe]
	public static double[] FromDoubleArray(nint array) { }

	[ThreadSafe]
	public static float[] FromFloatArray(nint array) { }

	[ThreadSafe]
	public static int[] FromIntArray(nint array) { }

	[ThreadSafe]
	public static long[] FromLongArray(nint array) { }

	[ThreadSafe]
	public static nint FromReflectedMethod(nint refMethod) { }

	[ThreadSafe]
	public static sbyte[] FromSByteArray(nint array) { }

	[ThreadSafe]
	public static short[] FromShortArray(nint array) { }

	[ThreadSafe]
	public static int GetArrayLength(nint array) { }

	[ThreadSafe]
	public static bool GetBooleanField(nint obj, nint fieldID) { }

	[ThreadSafe]
	public static char GetCharField(nint obj, nint fieldID) { }

	[ThreadSafe]
	public static double GetDoubleField(nint obj, nint fieldID) { }

	[ThreadSafe]
	public static nint GetFieldID(nint clazz, string name, string sig) { }

	private static nint GetFieldID_Injected(nint clazz, ref ManagedSpanWrapper name, ref ManagedSpanWrapper sig) { }

	[ThreadSafe]
	public static float GetFloatField(nint obj, nint fieldID) { }

	[ThreadSafe]
	public static int GetIntField(nint obj, nint fieldID) { }

	[ThreadSafe]
	public static long GetLongField(nint obj, nint fieldID) { }

	[ThreadSafe]
	public static nint GetMethodID(nint clazz, string name, string sig) { }

	private static nint GetMethodID_Injected(nint clazz, ref ManagedSpanWrapper name, ref ManagedSpanWrapper sig) { }

	[ThreadSafe]
	public static nint GetObjectArrayElement(nint array, int index) { }

	[ThreadSafe]
	public static nint GetObjectClass(nint obj) { }

	[ThreadSafe]
	public static nint GetObjectField(nint obj, nint fieldID) { }

	[ThreadSafe]
	public static sbyte GetSByteField(nint obj, nint fieldID) { }

	[ThreadSafe]
	public static short GetShortField(nint obj, nint fieldID) { }

	[ThreadSafe]
	public static bool GetStaticBooleanField(nint clazz, nint fieldID) { }

	[ThreadSafe]
	public static char GetStaticCharField(nint clazz, nint fieldID) { }

	[ThreadSafe]
	public static double GetStaticDoubleField(nint clazz, nint fieldID) { }

	[ThreadSafe]
	public static nint GetStaticFieldID(nint clazz, string name, string sig) { }

	private static nint GetStaticFieldID_Injected(nint clazz, ref ManagedSpanWrapper name, ref ManagedSpanWrapper sig) { }

	[ThreadSafe]
	public static float GetStaticFloatField(nint clazz, nint fieldID) { }

	[ThreadSafe]
	public static int GetStaticIntField(nint clazz, nint fieldID) { }

	[ThreadSafe]
	public static long GetStaticLongField(nint clazz, nint fieldID) { }

	[ThreadSafe]
	public static nint GetStaticMethodID(nint clazz, string name, string sig) { }

	private static nint GetStaticMethodID_Injected(nint clazz, ref ManagedSpanWrapper name, ref ManagedSpanWrapper sig) { }

	[ThreadSafe]
	public static nint GetStaticObjectField(nint clazz, nint fieldID) { }

	[ThreadSafe]
	public static sbyte GetStaticSByteField(nint clazz, nint fieldID) { }

	[ThreadSafe]
	public static short GetStaticShortField(nint clazz, nint fieldID) { }

	public static string GetStaticStringField(nint clazz, nint fieldID) { }

	[ThreadSafe]
	private static JStringBinding GetStaticStringFieldInternal(nint clazz, nint fieldID) { }

	private static void GetStaticStringFieldInternal_Injected(nint clazz, nint fieldID, out JStringBinding ret) { }

	public static string GetStringChars(nint str) { }

	[ThreadSafe]
	private static JStringBinding GetStringCharsInternal(nint str) { }

	private static void GetStringCharsInternal_Injected(nint str, out JStringBinding ret) { }

	public static string GetStringField(nint obj, nint fieldID) { }

	[ThreadSafe]
	private static JStringBinding GetStringFieldInternal(nint obj, nint fieldID) { }

	private static void GetStringFieldInternal_Injected(nint obj, nint fieldID, out JStringBinding ret) { }

	[RequiredByNativeCode]
	private static void InvokeAction(Action action) { }

	[ThreadSafe]
	public static bool IsSameObject(nint obj1, nint obj2) { }

	[ThreadSafe]
	public static nint NewGlobalRef(nint obj) { }

	[ThreadSafe]
	public static nint NewLocalRef(nint obj) { }

	public static nint NewObject(nint clazz, nint methodID, Span<jvalue> args) { }

	[ThreadSafe]
	public static nint NewObjectA(nint clazz, nint methodID, jvalue* args) { }

	[ThreadSafe]
	public static nint NewObjectArray(int size, nint clazz, nint obj) { }

	public static nint NewString(string chars) { }

	[ThreadSafe]
	private static nint NewStringFromStr(string chars) { }

	private static nint NewStringFromStr_Injected(ref ManagedSpanWrapper chars) { }

	[ThreadSafe]
	public static nint NewWeakGlobalRef(nint obj) { }

	[ThreadSafe]
	public static nint PopLocalFrame(nint ptr) { }

	[ThreadSafe]
	public static int PushLocalFrame(int capacity) { }

	[ThreadSafe]
	internal static void QueueDeleteGlobalRef(nint obj) { }

	[ThreadSafe]
	private static void ReleaseStringChars(JStringBinding str) { }

	private static void ReleaseStringChars_Injected(in JStringBinding str) { }

	[ThreadSafe]
	public static void SetObjectArrayElement(nint array, int index, nint obj) { }

	public static nint ToBooleanArray(bool[] array) { }

	[Obsolete("AndroidJNI.ToByteArray is obsolete. Use AndroidJNI.ToSByteArray method instead")]
	[ThreadSafe]
	public static nint ToByteArray(byte[] array) { }

	private static nint ToByteArray_Injected(ref ManagedSpanWrapper array) { }

	[ThreadSafe]
	public static nint ToCharArray(char* array, int length) { }

	public static nint ToCharArray(char[] array) { }

	[ThreadSafe]
	public static nint ToDoubleArray(double* array, int length) { }

	public static nint ToDoubleArray(double[] array) { }

	[ThreadSafe]
	public static nint ToFloatArray(float* array, int length) { }

	public static nint ToFloatArray(float[] array) { }

	public static nint ToIntArray(int[] array) { }

	[ThreadSafe]
	public static nint ToIntArray(int* array, int length) { }

	public static nint ToLongArray(long[] array) { }

	[ThreadSafe]
	public static nint ToLongArray(long* array, int length) { }

	public static nint ToObjectArray(nint[] array, nint arrayClass) { }

	[ThreadSafe]
	public static nint ToObjectArray(nint* array, int length, nint arrayClass) { }

	[ThreadSafe]
	public static nint ToSByteArray(sbyte* array, int length) { }

	public static nint ToSByteArray(sbyte[] array) { }

	public static nint ToShortArray(short[] array) { }

	[ThreadSafe]
	public static nint ToShortArray(short* array, int length) { }

}
