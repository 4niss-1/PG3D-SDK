//Type is in global namespace

internal sealed class WheelSpinner : WheelSpinnerBase
{
	[CompilerGenerated]
	private sealed class 丝丕下下丂丝丆丕丈 : IEnumerator<object>, IEnumerator, IDisposable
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
		public 丝丕下下丂丝丆丕丈(int <>1__state) { }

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
	private WheelProgressCellView 丛丘东丗丛业丏一丘; //Field offset: 0x90
	private Coroutine 丗一与下丁七丐丄丟; //Field offset: 0x98

	internal WheelProgressCellView 业三丐丝丄业业丈七
	{
		 get { } //Length: 8
	}

	public WheelSpinner() { }

	[IteratorStateMachine(typeof(丝丕下下丂丝丆丕丈))]
	private IEnumerator 一三丞下丘丄世丙丂(float 丝东与一丑万丅三不, int 丟一丟业丑世三丅丞, float 不丅七丞与丕丘丙丐) { }

	internal WheelProgressCellView 不且世丙丂丄不丄丞() { }

	private void 丗三丄且丏业丙丑专() { }

	internal override void 丝一世丒丈上丟上不(WheelProgressCellView 世丘丂且丄丗一七世) { }

}
