namespace RilisoftBot;

internal class FiringShotBot : BaseShootingBot, 丄与丂丑不丛丄丆业, 丒专丌丂丑万东丆三, 丙丟不专业丑丝丞丐
{
	[CompilerGenerated]
	private sealed class 丂丛专且不丗丆丆丕 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FiringShotBot <>4__this; //Field offset: 0x20
		public ParticleSystem effect; //Field offset: 0x28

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
		public 丂丛专且不丗丆丆丕(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丝丞东万丟一一丂上 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FiringShotBot <>4__this; //Field offset: 0x20
		public GameObject effect; //Field offset: 0x28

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
		public 丝丞东万丟一一丂上(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丞丈丒丘东丆七下丘 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FiringShotBot <>4__this; //Field offset: 0x20
		public ParticleSystem effect; //Field offset: 0x28
		public Transform pointFire; //Field offset: 0x30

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
		public 丞丈丒丘东丆七下丘(int <>1__state) { }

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

	private bool 丏七丄且一万丞下且; //Field offset: 0x378
	[Header("Firing settings")]
	[Range(0.1, 1)]
	public float chanceMakeDamage; //Field offset: 0x37C
	public float timeShowFireEffect; //Field offset: 0x380
	public bool checkCanDamagePlayer; //Field offset: 0x384

	public override float 丅专上上丛业丑丑三
	{
		 get { } //Length: 9
		 set { } //Length: 9
	}

	public FiringShotBot() { }

	public override float get_p_chanceMakeDamage() { }

	private void OnEnable() { }

	public override void set_p_chanceMakeDamage(float 丒丂丐丘丂三丅丐丕) { }

	protected virtual void 万丄丅三丝业丒丒东(Transform 不一丅丆上东且万丙, GameObject 丗丛与丝丂丟业上丗, bool 丒专丕三专丏丒万一 = false, float 七丄东丅万专万丛丏 = 0, float 三下丅丑三丏丞三一 = 2, float 丙丏丕丏七万专下丒 = 10) { }

	[IteratorStateMachine(typeof(丝丞东万丟一一丂上))]
	private IEnumerator 三丑不丐丈丄万万业(GameObject 丛丕丏上丄丙丙三丏) { }

	[IteratorStateMachine(typeof(丂丛专且不丗丆丆丕))]
	private IEnumerator 三丑不丐丈丄万万业(ParticleSystem 丛丕丏上丄丙丙三丏) { }

	[IteratorStateMachine(typeof(丞丈丒丘东丆七下丘))]
	private IEnumerator 三丑不丐丈丄万万业(Transform 不一丅丆上东且万丙, ParticleSystem 丛丕丏上丄丙丙三丏) { }

	protected virtual void 丌丅丈丂东丛丑且丑() { }

	private ParticleSystem 专七不丐丞下一丛东() { }

	protected virtual void 丝丆丟丟且丏一丆丆(int 丛丁下不丁丌业丆下) { }

	protected virtual void 丝丐丌丘丁丑丝下丟() { }

}
