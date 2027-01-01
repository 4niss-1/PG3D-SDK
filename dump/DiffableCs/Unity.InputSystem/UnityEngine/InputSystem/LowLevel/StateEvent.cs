namespace UnityEngine.InputSystem.LowLevel;

public struct StateEvent : IInputEventTypeInfo
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <stateData>e__FixedBuffer
	{
		public byte FixedElementField; //Field offset: 0x0

	}

	public const int Type; //Field offset: 0x0
	internal const int kStateDataSizeToSubtract; //Field offset: 0x0
	public InputEvent baseEvent; //Field offset: 0x0
	public FourCC stateFormat; //Field offset: 0x14
	[FixedBuffer(typeof(byte), 1)]
	internal <stateData>e__FixedBuffer stateData; //Field offset: 0x18

	public void* state
	{
		 get { } //Length: 5
	}

	public uint stateSizeInBytes
	{
		 get { } //Length: 19
	}

	public FourCC typeStatic
	{
		 get { } //Length: 6
	}

	public static StateEvent* From(InputEventPtr ptr) { }

	public static NativeArray<byte> From(InputDevice device, out InputEventPtr eventPtr, Allocator allocator = 2) { }

	private static NativeArray<byte> From(InputDevice device, out InputEventPtr eventPtr, Allocator allocator, bool useDefaultState) { }

	public static NativeArray<byte> FromDefaultStateFor(InputDevice device, out InputEventPtr eventPtr, Allocator allocator = 2) { }

	internal static StateEvent* FromUnchecked(InputEventPtr ptr) { }

	public void* get_state() { }

	public uint get_stateSizeInBytes() { }

	public FourCC get_typeStatic() { }

	public static int GetEventSizeWithPayload() { }

	public TState GetState() { }

	public static TState GetState(InputEventPtr ptr) { }

	public InputEventPtr ToEventPtr() { }

}
