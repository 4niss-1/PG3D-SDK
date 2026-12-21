//Type is in global namespace

internal sealed class ScreenSizePrefabSelector : PGBehaviour
{
	private class Selection
	{
		[Header("Ratio from (inclusive)")]
		[SerializeField]
		private float ratioFrom; //Field offset: 0x10
		[Header("Ratio to (inclusive)")]
		[SerializeField]
		private float ratioTo; //Field offset: 0x14
		[SerializeField]
		private GameObject target; //Field offset: 0x18

		public float RatioFrom
		{
			 get { } //Length: 6
		}

		public float RatioTo
		{
			 get { } //Length: 6
		}

		public GameObject Target
		{
			 get { } //Length: 5
		}

		public Selection() { }

		public float get_RatioFrom() { }

		public float get_RatioTo() { }

		public GameObject get_Target() { }

	}

	[CompilerGenerated]
	private sealed class 丝丐丐且丞丄丛丛七 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ScreenSizePrefabSelector <>4__this; //Field offset: 0x20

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
		public 丝丐丐且丞丄丛丛七(int <>1__state) { }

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
	private List<Selection> selections; //Field offset: 0x50
	[SerializeField]
	private Selection defaultSelection; //Field offset: 0x58
	[Header("Amount of digits after the decimal point when comparing screen ratios")]
	[SerializeField]
	private int precision; //Field offset: 0x60

	public ScreenSizePrefabSelector() { }

	private void OnEnable() { }

	private void 丅丈丝丐丘丄世丌业() { }

	[IteratorStateMachine(typeof(丝丐丐且丞丄丛丛七))]
	private IEnumerator 丐丂丅不丅丛丞丕丐() { }

	private float 丐丕丒世丅不丕丌丄(float 丒丂丐丘丂三丅丐丕, int 一不丞丐丑专业业丛) { }

	private bool 丟丞业专业丒业丌丟(Selection 丑丁丂且东且上丗丗, float 丄下七一三丄丛丘丂) { }

}
