//Type is in global namespace

internal sealed class UVCoordinatesSwitcher : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 与丏丕七丆丘丅世上 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UVCoordinatesSwitcher <>4__this; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x28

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
		public 与丏丕七丆丘丅世上(int <>1__state) { }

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
	private List<Vector2> uvOffsets; //Field offset: 0x50
	[SerializeField]
	private List<float> delays; //Field offset: 0x58
	[SerializeField]
	private string texturePropertyName; //Field offset: 0x60
	[SerializeField]
	private bool isCyclic; //Field offset: 0x68
	[SerializeField]
	private Renderer rendererToSwitch; //Field offset: 0x70
	private IEnumerator 丙丕丆丏丙且丝丁丑; //Field offset: 0x78
	private int 丝与上七丄与三丂与; //Field offset: 0x80

	public UVCoordinatesSwitcher() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[IteratorStateMachine(typeof(与丏丕七丆丘丅世上))]
	private IEnumerator 专七丏丕丄丝东与三(int 不丈三丝与业丗丙与) { }

}
