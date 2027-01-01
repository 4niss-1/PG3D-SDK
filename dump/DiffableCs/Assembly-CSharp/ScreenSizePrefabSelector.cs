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
	private sealed class 万且丐下丅丟丈一丘 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ScreenSizePrefabSelector <>4__this; //Field offset: 0x20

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
		public 万且丐下丅丟丈一丘(int <>1__state) { }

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
	private List<Selection> selections; //Field offset: 0x50
	[SerializeField]
	private Selection defaultSelection; //Field offset: 0x58
	[Header("Amount of digits after the decimal point when comparing screen ratios")]
	[SerializeField]
	private int precision; //Field offset: 0x60

	public ScreenSizePrefabSelector() { }

	private void OnEnable() { }

	private bool 丄且上丙下丏丑丞丟(Selection 业世丌丞丐丗丛丅丘, float 世丏丑丑丂丅丌丈东) { }

	private float 丈专且丙世与丒丂三(float 丁丗世下七丒丑丏丒, int 下上丏丏丁丒丄东丙) { }

	[IteratorStateMachine(typeof(万且丐下丅丟丈一丘))]
	private IEnumerator 世丈与丞丗丆丟丐万() { }

	private void 丝丟专丐万丛专丟丐() { }

}
