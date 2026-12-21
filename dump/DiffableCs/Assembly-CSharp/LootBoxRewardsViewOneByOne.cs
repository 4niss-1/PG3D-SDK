//Type is in global namespace

internal sealed class LootBoxRewardsViewOneByOne : LootBoxRewardsView
{
	[CompilerGenerated]
	private sealed class 专丄丌丂丐丌不丏丏 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LootBoxRewardsViewOneByOne <>4__this; //Field offset: 0x20
		private Enumerator<丙业上丌下丐丌下三> <>7__wrap1; //Field offset: 0x28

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
		public 专丄丌丂丐丌不丏丏(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 业丝一丆丅丟不东一() { }

	}

	[Header("One by One Settings")]
	[SerializeField]
	private WidgetLayout rewardsLayout; //Field offset: 0x118
	public float startDelay; //Field offset: 0x120
	public float timeStep; //Field offset: 0x124
	public float finishDelay; //Field offset: 0x128

	public LootBoxRewardsViewOneByOne() { }

	[IteratorStateMachine(typeof(专丄丌丂丐丌不丏丏))]
	protected virtual IEnumerator 下丏七丙丟下丘丏世() { }

	internal virtual void 丌不丁丏丂丟不丌下() { }

}
