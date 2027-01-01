namespace RilisoftBot;

internal class FiringShotBot : BaseShootingBot, 丄丂与丈下丑七上一, 丕丛不丂丆上丁丅万, 丐丟下丈丙下七丕丝
{
	[CompilerGenerated]
	private sealed class 一丞丅丛世专丗七丏 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FiringShotBot <>4__this; //Field offset: 0x20
		public ParticleSystem effect; //Field offset: 0x28
		public Transform pointFire; //Field offset: 0x30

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
		public 一丞丅丛世专丗七丏(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 与上丒丞丝一丙丂上 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FiringShotBot <>4__this; //Field offset: 0x20
		public GameObject effect; //Field offset: 0x28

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
		public 与上丒丞丝一丙丂上(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 东世丒丐万丘专丂丌 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FiringShotBot <>4__this; //Field offset: 0x20
		public ParticleSystem effect; //Field offset: 0x28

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
		public 东世丒丐万丘专丂丌(int <>1__state) { }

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

	private bool 与丙下丘丅丘万上与; //Field offset: 0x378
	[Header("Firing settings")]
	[Range(0.1, 1)]
	public float chanceMakeDamage; //Field offset: 0x37C
	public float timeShowFireEffect; //Field offset: 0x380
	public bool checkCanDamagePlayer; //Field offset: 0x384

	public float 丗上三业丟丛丛三不
	{
		 get { } //Length: 9
		 set { } //Length: 9
	}

	public FiringShotBot() { }

	public float get_p_chanceMakeDamage() { }

	private void OnEnable() { }

	public void set_p_chanceMakeDamage(float 丁丗世下七丒丑丏丒) { }

	private ParticleSystem 丂丆丁业上专丗下丅() { }

	protected override void 丈不丘下丄丙丟专世(int 丐万且丂东丒丒下七) { }

	protected override void 丈与丅一且丄丒且丕() { }

	[IteratorStateMachine(typeof(与上丒丞丝一丙丂上))]
	private IEnumerator 下业丟丙下东七业丏(GameObject 丛丂七东且丏丐世丞) { }

	[IteratorStateMachine(typeof(东世丒丐万丘专丂丌))]
	private IEnumerator 下业丟丙下东七业丏(ParticleSystem 丛丂七东且丏丐世丞) { }

	[IteratorStateMachine(typeof(一丞丅丛世专丗七丏))]
	private IEnumerator 下业丟丙下东七业丏(Transform 下下丒七东且丛业丕, ParticleSystem 丛丂七东且丏丐世丞) { }

	protected override void 且丄丄丗万且丆丟丅() { }

	protected override void 世丙七七与丛七且丅(Transform 下下丒七东且丛业丕, GameObject 世丐不世不东万丘丈, bool 丒丙丏一丐丟丟丆丝 = false, float 丏丏丑下世专上不丛 = 0, float 三丗丐丐丗一丗丂三 = 2, float 丏与一一丆丂世丐且 = 10) { }

}
