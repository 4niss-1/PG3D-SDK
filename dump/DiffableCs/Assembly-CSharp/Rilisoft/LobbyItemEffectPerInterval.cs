namespace Rilisoft;

internal abstract class LobbyItemEffectPerInterval : LobbyItemEffectHandler
{
	[CompilerGenerated]
	private sealed class 三一丟丗业丐丑丒丐
	{
		public string rewardedItemId; //Field offset: 0x10

		public 三一丟丗业丐丑丒丐() { }

		internal void 丆世丅丝丙丈丙且丄(丞上一一丅丑不丄丒 _) { }

	}

	[CompilerGenerated]
	private sealed class 且不丈上丐丝七业丂 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LobbyItemEffectPerInterval <>4__this; //Field offset: 0x20
		private WaitForSecondsRealtime <waitForSecondsRealtime>5__2; //Field offset: 0x28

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
		public 且不丈上丐丝七业丂(int <>1__state) { }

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

	internal static readonly 且一丏丘丟丒丗丁丑 丟丅丟丁东一丌丟与; //Field offset: 0x0
	private Coroutine 丛丕不与丐丅下世上; //Field offset: 0x30

	protected abstract 丙丑一万丕一丟丂丐 丅丁丅一且丗丁丆丁
	{
		 get { } //Length: 0
	}

	private static LobbyItemEffectPerInterval() { }

	protected LobbyItemEffectPerInterval() { }

	protected virtual void OnEnable() { }

	public virtual void Remove() { }

	protected abstract bool 丅万丆三下一三丆丞(int 丑丈丂丏丅丛丗与世) { }

	internal void 丐丌且丕下丗丌不丑() { }

	protected abstract 丙丑一万丕一丟丂丐 专且业丆丙丙丒丒丙() { }

	protected virtual void 丘丅业丅不丑丟丗丟() { }

	[IteratorStateMachine(typeof(且不丈上丐丝七业丂))]
	private IEnumerator 东丅丐丄丞丛且丏丅() { }

}
