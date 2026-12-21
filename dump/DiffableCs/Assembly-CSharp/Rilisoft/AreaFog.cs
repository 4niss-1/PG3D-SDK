namespace Rilisoft;

public class AreaFog : AreaBase
{
	[CompilerGenerated]
	private sealed class 丟一丘丄丘丛且万丕 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丟一丘丄丘丛且万丕(int <>1__state) { }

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
	[丟世世三下一七丆丄]
	private FogSettings _prevSettings; //Field offset: 0x60
	[SerializeField]
	[丟世世三下一七丆丄]
	private SkySettings _prevSkySettings; //Field offset: 0x68
	[SerializeField]
	private FogSettings _settings; //Field offset: 0x70
	[SerializeField]
	private SkySettings _skySettings; //Field offset: 0x78
	private CancellationTokenSource 丗专丈丟三丞世丌与; //Field offset: 0x80
	[SerializeField]
	private float animationTime; //Field offset: 0x88
	[SerializeField]
	private bool changeSky; //Field offset: 0x8C

	private bool 不世丈丈丞下丝一丞
	{
		private get { } //Length: 67
	}

	public AreaFog() { }

	protected virtual void Awake() { }

	public virtual void CheckIn(GameObject 丟丛上丗三丒丗丘丁) { }

	public virtual void CheckOut(GameObject 丘丞丏下且丛丒上丈) { }

	private bool 丁丝丝一世丂一丟丞() { }

	[IteratorStateMachine(typeof(丟一丘丄丘丛且万丕))]
	private IEnumerator 业七丐丄不丞且万东(FogSettings 丛丆世丑丌三丌丙东, SkySettings 丑丄丑丟丘东万丌上, float 丄且丙丐上丞丅且丅, CancellationToken 丏丙七丙丘与丅丏不) { }

}
