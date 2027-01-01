//Type is in global namespace

[RequireComponent(typeof(UIAnchor))]
public class iPhoneXOrientationDetector : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ButtonJoystickAdjust, Transform> <>9__6_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal Transform 上丞世世东丁东丅丅(ButtonJoystickAdjust j) { }

	}

	[CompilerGenerated]
	private sealed class 丏丛三七丈丐丅一丒 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public iPhoneXOrientationDetector <>4__this; //Field offset: 0x20

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public 丏丛三七丈丐丅一丒(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[SerializeField]
	private UIAnchor anchor; //Field offset: 0x20
	[SerializeField]
	private Transform[] buttons; //Field offset: 0x28
	private DeviceOrientation 丞丘上东丟丏七丄三; //Field offset: 0x30
	private bool 丆丆下丙世下且与三; //Field offset: 0x34
	private bool 不丏一丗业上丁丈丟; //Field offset: 0x35

	public iPhoneXOrientationDetector() { }

	public void Init() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void SetCoordForSave() { }

	private DeviceOrientation 丆丟丑与丝丕且丐与() { }

	[IteratorStateMachine(typeof(丏丛三七丈丐丅一丒))]
	private IEnumerator 丑一丟七丆东东丄业() { }

	private void 丕丐世丞业下丗且丟(DeviceOrientation 丛且丈丕丅上下世不) { }

}
