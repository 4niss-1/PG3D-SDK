//Type is in global namespace

internal sealed class LootBoxRewardsViewOneByOneSingle : LootBoxRewardsView
{
	[CompilerGenerated]
	private sealed class 专不丆上上丂丙丏丄 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LootBoxRewardsViewOneByOneSingle <>4__this; //Field offset: 0x20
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
		public 专不丆上上丂丙丏丄(int <>1__state) { }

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

	[CompilerGenerated]
	private Action<丙业上丌下丐丌下三> 丕丌丑丂丞下丏丝丑; //Field offset: 0x118
	[Header("Animation Settings")]
	public float startDelay; //Field offset: 0x120
	public float timeStep; //Field offset: 0x124
	public float finishDelay; //Field offset: 0x128
	[Header("Additional Settings")]
	[SerializeField]
	private LootBoxRewardView droppedRewardView; //Field offset: 0x130
	private float 丂专与一丆丞东丌丁; //Field offset: 0x138

	internal event Action<丙业上丌下丐丌下三> 丕丌丑丂丞下丏丝丑
	{
		[CompilerGenerated]
		internal add { } //Length: 186
		[CompilerGenerated]
		internal remove { } //Length: 186
	}

	public LootBoxRewardsViewOneByOneSingle() { }

	public void U_ShowNext() { }

	[IteratorStateMachine(typeof(专不丆上上丂丙丏丄))]
	protected virtual IEnumerator 下丏七丙丟下丘丏世() { }

	internal virtual void 丌不丁丏丂丟不丌下() { }

	[CompilerGenerated]
	internal void 丒丑丏丙丆业不东丂(Action<丙业上丌下丐丌下三> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 丗丞与丅丅丆丈丁丏(Action<丙业上丌下丐丌下三> 丒丂丐丘丂三丅丐丕) { }

}
