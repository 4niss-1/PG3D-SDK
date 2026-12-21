namespace Rilisoft;

public abstract class FortItemEffectPerInterval : FortItemEffectHandler
{
	[CompilerGenerated]
	private sealed class 世丝万丛丌东丘丈丆 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FortItemEffectPerInterval <>4__this; //Field offset: 0x20
		private WaitForSecondsRealtime <waitForRealSeconds>5__2; //Field offset: 0x28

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
		public 世丝万丛丌东丘丈丆(int <>1__state) { }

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

	protected 丛丝上丂世丁丒万丝 上丟七丒东丁丙三上; //Field offset: 0x30
	[SerializeField]
	[丟世世三下一七丆丄]
	protected float TimeLeft; //Field offset: 0x38

	protected abstract long 丅丁丅一且丗丁丆丁
	{
		 get { } //Length: 0
	}

	protected FortItemEffectPerInterval() { }

	protected virtual void OnEnable() { }

	public virtual void Remove() { }

	protected abstract bool 丅万丆三下一三丆丞(int 丑丈丂丏丅丛丗与世) { }

	protected abstract long 专且业丆丙丙丒丒丙() { }

	protected virtual void 丘丅业丅不丑丟丗丟() { }

	[IteratorStateMachine(typeof(世丝万丛丌东丘丈丆))]
	private IEnumerator 东丅丐丄丞丛且丏丅() { }

}
