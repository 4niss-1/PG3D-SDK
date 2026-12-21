//Type is in global namespace

internal sealed class UVCoordinatesSwitcher : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 上丑丏丛丟业与丞丐 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UVCoordinatesSwitcher <>4__this; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x28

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
		public 上丑丏丛丟业与丞丐(int <>1__state) { }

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
	private List<Vector2> uvOffsets; //Field offset: 0x50
	[SerializeField]
	private List<Single> delays; //Field offset: 0x58
	[SerializeField]
	private string texturePropertyName; //Field offset: 0x60
	[SerializeField]
	private bool isCyclic; //Field offset: 0x68
	[SerializeField]
	private Renderer rendererToSwitch; //Field offset: 0x70
	private IEnumerator 丑不万一丞丝丑与丕; //Field offset: 0x78
	private int 丕丗丙专丌丝不丗丙; //Field offset: 0x80

	public UVCoordinatesSwitcher() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[IteratorStateMachine(typeof(上丑丏丛丟业与丞丐))]
	private IEnumerator 丄丄一丆丙与三专上(int 与一丄七丌丁万不丐) { }

}
