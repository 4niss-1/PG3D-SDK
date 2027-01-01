namespace UnityEngine.Jobs;

[DefaultMember("Item")]
[NativeType(Header = "Runtime/Transform/ScriptBindings/TransformAccess.bindings.h", CodegenOptions = CodegenOptions::Custom (1))]
public struct TransformAccessArray : IDisposable
{
	private nint m_TransformArray; //Field offset: 0x0

	public bool isCreated
	{
		 get { } //Length: 10
	}

	public Transform Item
	{
		 get { } //Length: 106
	}

	public int length
	{
		 get { } //Length: 51
	}

	public TransformAccessArray(int capacity, int desiredJobCount = -1) { }

	[NativeMethod(Name = "TransformAccessArrayBindings::AddTransform", IsFreeFunction = True)]
	private static void Add(nint transformArrayIntPtr, Transform transform) { }

	public void Add(Transform transform) { }

	private static void Add_Injected(nint transformArrayIntPtr, nint transform) { }

	public static void Allocate(int capacity, int desiredJobCount, out TransformAccessArray array) { }

	[NativeMethod(Name = "TransformAccessArrayBindings::Create", IsFreeFunction = True)]
	private static nint Create(int capacity, int desiredJobCount) { }

	[NativeMethod(Name = "DestroyTransformAccessArray", IsFreeFunction = True)]
	private static void DestroyTransformAccessArray(nint transformArray) { }

	public void Dispose() { }

	public bool get_isCreated() { }

	public Transform get_Item(int index) { }

	public int get_length() { }

	[NativeMethod(Name = "TransformAccessArrayBindings::GetLength", IsFreeFunction = True)]
	internal static int GetLength(nint transformArrayIntPtr) { }

	[NativeMethod(Name = "TransformAccessArrayBindings::GetSortedToUserIndex", IsThreadSafe = True, IsFreeFunction = True, ThrowsException = True)]
	internal static nint GetSortedToUserIndex(nint transformArrayIntPtr) { }

	[NativeMethod(Name = "TransformAccessArrayBindings::GetSortedTransformAccess", IsThreadSafe = True, IsFreeFunction = True, ThrowsException = True)]
	internal static nint GetSortedTransformAccess(nint transformArrayIntPtr) { }

	[NativeMethod(Name = "TransformAccessArrayBindings::GetTransform", IsFreeFunction = True, ThrowsException = True)]
	internal static Transform GetTransform(nint transformArrayIntPtr, int index) { }

	private static nint GetTransform_Injected(nint transformArrayIntPtr, int index) { }

	internal nint GetTransformAccessArrayForSchedule() { }

}
