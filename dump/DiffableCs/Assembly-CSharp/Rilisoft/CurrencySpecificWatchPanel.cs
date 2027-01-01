namespace Rilisoft;

internal sealed class CurrencySpecificWatchPanel : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 上丏丏丑丁万丑丕丘 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CurrencySpecificWatchPanel <>4__this; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x28
		private WaitForSecondsRealtime <wait>5__3; //Field offset: 0x30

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
		public 上丏丏丑丁万丑丕丘(int <>1__state) { }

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

	internal event EventHandler 丅丄业丅世一且不七
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	internal event EventHandler 丏丙世业与与下丐丂
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	internal UILabel RewardLabel
	{
		 get { } //Length: 5
	}

	internal UIButton WatchButton
	{
		 get { } //Length: 5
	}

	internal UILabel WatchHeader
	{
		 get { } //Length: 5
	}

	internal UILabel WatchTimer
	{
		 get { } //Length: 5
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

	[IteratorStateMachine(typeof(上丏丏丑丁万丑丕丘))]
	private IEnumerator 一丏丕丝丄丐丟业不() { }

	[CompilerGenerated]
	internal void 万丞丆丙丆专丟万七(EventHandler 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 不上丆万丑万丑丁丄(EventHandler 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 世专七丟丝下丅丌丒(EventHandler 丁丗世下七丒丑丏丒) { }

	private void 丙丄与且丘丑丗丛丗(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	private void 业丌丄下上丘业丌丙() { }

	[CompilerGenerated]
	internal void 丝丕不丏七万丈丗且(EventHandler 丁丗世下七丒丑丏丒) { }

}
