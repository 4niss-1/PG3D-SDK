//Type is in global namespace

internal sealed class WheelSpinner : WheelSpinnerBase
{
	[CompilerGenerated]
	private sealed class 丑丙丙丐丑丁丟丘且 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WheelSpinner <>4__this; //Field offset: 0x20
		public float finalRotation; //Field offset: 0x28
		public int fullSpinCount; //Field offset: 0x2C
		public float duration; //Field offset: 0x30
		private Transform <source>5__2; //Field offset: 0x38
		private float <startRotation>5__3; //Field offset: 0x40
		private float <endRotation>5__4; //Field offset: 0x44
		private float <t>5__5; //Field offset: 0x48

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
		public 丑丙丙丐丑丁丟丘且(int <>1__state) { }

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
	private Transform spinnerTransfotm; //Field offset: 0x60
	[SerializeField]
	private WheelLayout wheelLayout; //Field offset: 0x68
	[SerializeField]
	private WheelDragger wheelDragger; //Field offset: 0x70
	[SerializeField]
	private bool counterClockwise; //Field offset: 0x78
	[SerializeField]
	private int fullSpinCount; //Field offset: 0x7C
	[SerializeField]
	private float duration; //Field offset: 0x80
	[SerializeField]
	private float randomOffPercent; //Field offset: 0x84
	[SerializeField]
	private AnimationCurve animationCurve; //Field offset: 0x88
	private WheelProgressCellView 丒丁丞丞丙丑专丆七; //Field offset: 0x90
	private Coroutine 丏丆丞业丆丂丐万东; //Field offset: 0x98

	internal WheelProgressCellView 丌上丞丝丞丞与丗七
	{
		internal get { } //Length: 8
	}

	public WheelSpinner() { }

	internal WheelProgressCellView 丗业七丂丑与丁丒上() { }

	internal virtual void 业丞专丌丛上丏上丗(WheelProgressCellView 世上丑丅丛七丏七丂) { }

	[IteratorStateMachine(typeof(丑丙丙丐丑丁丟丘且))]
	private IEnumerator 丝一世七丆与丝丂东(float 丈万丙丘丑世丁丗业, int 丄丞丟丛丏丄丒下一, float 上丆丈丗且丝丙丞七) { }

	private void 丟专东业万丅丈与丈() { }

}
