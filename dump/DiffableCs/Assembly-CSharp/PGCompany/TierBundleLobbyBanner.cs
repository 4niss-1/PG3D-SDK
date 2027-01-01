namespace PGCompany;

internal sealed class TierBundleLobbyBanner : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丗一专丐七丌丅丝丗 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TierBundleLobbyBanner <>4__this; //Field offset: 0x20
		private float <blockShowTime>5__2; //Field offset: 0x28
		private float <hideShowTime>5__3; //Field offset: 0x2C
		private float <contentChangeTimeLeft>5__4; //Field offset: 0x30
		private int <changeCounter>5__5; //Field offset: 0x34
		private UIWidget <currentContainer>5__6; //Field offset: 0x38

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
		public 丗一专丐七丌丅丝丗(int <>1__state) { }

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
	private UILabel _timerLabel; //Field offset: 0x50
	[SerializeField]
	private UIWidget _oneItemContainer; //Field offset: 0x58
	[SerializeField]
	private UIWidget _twoItemsContainer; //Field offset: 0x60
	private 且三丌丒万一丄丈丕 丈丆丐一丆丅一丘丗; //Field offset: 0x68
	private string 丌不丁丁丌丆业丐丈; //Field offset: 0x70
	private Coroutine 丞丕丘丑与丌丗不丒; //Field offset: 0x78

	public TierBundleLobbyBanner() { }

	private void OnDestroy() { }

	private void Start() { }

	public void U_ShowBanner() { }

	[IteratorStateMachine(typeof(丗一专丐七丌丅丝丗))]
	private IEnumerator 丌一七丞丕丄丟丟七() { }

	internal bool 丛一与丞丕丈东丗丕(BonusData 七上业丄丙七三丏下) { }

}
