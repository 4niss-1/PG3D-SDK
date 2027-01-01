namespace Rilisoft;

public class AreaFog : AreaBase
{
	[CompilerGenerated]
	private sealed class 丛且丁丈丌万与上丌 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		public AreaFog <>4__this; //Field offset: 0x28
		public FogSettings toFog; //Field offset: 0x30
		public SkySettings toSky; //Field offset: 0x38
		public float time; //Field offset: 0x40
		private FogSettings <fromFog>5__2; //Field offset: 0x48
		private SkySettings <fromSky>5__3; //Field offset: 0x50
		private Material <SkyMat>5__4; //Field offset: 0x58
		private float <elapsed>5__5; //Field offset: 0x60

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
		public 丛且丁丈丌万与上丌(int <>1__state) { }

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
	[三且丅丄专丈且丂丂]
	private FogSettings _prevSettings; //Field offset: 0x60
	[SerializeField]
	[三且丅丄专丈且丂丂]
	private SkySettings _prevSkySettings; //Field offset: 0x68
	[SerializeField]
	private FogSettings _settings; //Field offset: 0x70
	[SerializeField]
	private SkySettings _skySettings; //Field offset: 0x78
	private CancellationTokenSource 丌丅上丝与丙丘丒丌; //Field offset: 0x80
	[SerializeField]
	private float animationTime; //Field offset: 0x88
	[SerializeField]
	private bool changeSky; //Field offset: 0x8C

	private bool 业东丐丄一一丅丈丆
	{
		 get { } //Length: 67
	}

	public AreaFog() { }

	protected override void Awake() { }

	public override void CheckIn(GameObject 下丛丏且丒丕丄丒丕) { }

	public override void CheckOut(GameObject 丑丗丛专东丐下专丐) { }

	private bool 丅丛三丐丐丘丑东上() { }

	[IteratorStateMachine(typeof(丛且丁丈丌万与上丌))]
	private IEnumerator 丌万一丂丝丐万不丕(FogSettings 丛不上三丈万丘丟丌, SkySettings 丙丙三丈东丞丗丘丅, float 丐业丁丞不丕且与七, CancellationToken 专丒丕三丛丆丛丑丌) { }

}
