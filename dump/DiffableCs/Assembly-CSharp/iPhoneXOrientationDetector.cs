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

		internal Transform 丝丐上丘上丅且丐丐(ButtonJoystickAdjust j) { }

	}

	[CompilerGenerated]
	private sealed class 丌东丑七且丞七与上 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public iPhoneXOrientationDetector <>4__this; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 丌东丑七且丞七与上(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[SerializeField]
	private UIAnchor anchor; //Field offset: 0x20
	[SerializeField]
	private Transform[] buttons; //Field offset: 0x28
	private DeviceOrientation 丆丑丅丘一丞丅与与; //Field offset: 0x30
	private bool 丂丟丞丑与丁丘丟一; //Field offset: 0x34
	private bool 且世丅三丘丗且不上; //Field offset: 0x35

	public iPhoneXOrientationDetector() { }

	public void Init() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void SetCoordForSave() { }

	private void 丈丐不丑万七丞与丆(DeviceOrientation 丅丆丏丄七丂丑世七) { }

	private DeviceOrientation 三丁上万三丘三丐下() { }

	[IteratorStateMachine(typeof(丌东丑七且丞七与上))]
	private IEnumerator 丘丂下丙丐丑丆丄丏() { }

}
