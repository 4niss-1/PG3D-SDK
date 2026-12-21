namespace Rilisoft;

internal sealed class CurrencySpecificWatchPanel : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丟且丂一丟不丏不丌 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CurrencySpecificWatchPanel <>4__this; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x28
		private WaitForSecondsRealtime <wait>5__3; //Field offset: 0x30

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
		public 丟且丂一丟不丏不丌(int <>1__state) { }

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
	private List<UILabel> _damageLabel; //Field offset: 0x20
	[SerializeField]
	private UILabel _labelProgressNum; //Field offset: 0x28
	[SerializeField]
	private UISprite _progressBarFon; //Field offset: 0x30
	[SerializeField]
	private UISprite _progressBarHP; //Field offset: 0x38
	[SerializeField]
	private UISprite _progressBarOldHP; //Field offset: 0x40
	[SerializeField]
	private UIButton searchButton; //Field offset: 0x48
	[CompilerGenerated]
	private EventHandler ClosePressed; //Field offset: 0x50
	[CompilerGenerated]
	private EventHandler WatchPressed; //Field offset: 0x58
	[SerializeField]
	private UILabel watchHeader; //Field offset: 0x60
	[SerializeField]
	private UILabel watchTimer; //Field offset: 0x68
	[SerializeField]
	private UIButton watchButton; //Field offset: 0x70
	[SerializeField]
	private UILabel _rewardLabel; //Field offset: 0x78

	internal event EventHandler 专丄丒丂丆专丞丑丐
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event EventHandler 丗丏丝丅七丙上丕一
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal UILabel RewardLabel
	{
		internal get { } //Length: 5
	}

	internal UIButton WatchButton
	{
		internal get { } //Length: 5
	}

	internal UILabel WatchHeader
	{
		internal get { } //Length: 5
	}

	internal UILabel WatchTimer
	{
		internal get { } //Length: 5
	}

	public CurrencySpecificWatchPanel() { }

	internal UILabel get_RewardLabel() { }

	internal UIButton get_WatchButton() { }

	internal UILabel get_WatchHeader() { }

	internal UILabel get_WatchTimer() { }

	public void OnClose() { }

	private void OnDisable() { }

	public void OnEnable() { }

	public void OnGetRewardOpen() { }

	public void OnWatch() { }

	private void 丁一丌东丞三丅丕丅(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	[CompilerGenerated]
	internal void 三不丈丆丈丁丆丑丑(EventHandler 丒丂丐丘丂三丅丐丕) { }

	[IteratorStateMachine(typeof(丟且丂一丟不丏不丌))]
	private IEnumerator 与丛丙丙不丄丙丞丟() { }

	[CompilerGenerated]
	internal void 丒丁三丈万世丛丏不(EventHandler 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 且丅下东丞丂不一三(EventHandler 丒丂丐丘丂三丅丐丕) { }

	private void 丙丈丁丒丛丑丐与业() { }

	[CompilerGenerated]
	internal void 丞三丄丙丐丛丝丒且(EventHandler 丒丂丐丘丂三丅丐丕) { }

}
