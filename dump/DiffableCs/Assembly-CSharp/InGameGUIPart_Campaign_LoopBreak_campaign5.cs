//Type is in global namespace

public class InGameGUIPart_Campaign_LoopBreak_campaign5 : InGameGUIPartContainer
{
	[CompilerGenerated]
	private sealed class 丏丗七丏丛上丟上丏 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public SimpleTweenePlayer tweener; //Field offset: 0x20
		public InGameGUIPart_Campaign_LoopBreak_campaign5 <>4__this; //Field offset: 0x28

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
		public 丏丗七丏丛上丟上丏(int <>1__state) { }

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

	private const string 业专且丐丞丄丏丟不; //Field offset: 0x0
	[SerializeField]
	private UILabel killMobsLabel; //Field offset: 0x28
	[SerializeField]
	private SimpleTweenePlayer holderNotifRun; //Field offset: 0x30
	[SerializeField]
	private SimpleTweenePlayer holderNotifKillMobs; //Field offset: 0x38
	[SerializeField]
	private SimpleTweenePlayer holderNotifTimeRanOut; //Field offset: 0x40
	[SerializeField]
	private SimpleTweenePlayer holderActivateCheckpoint; //Field offset: 0x48
	[SerializeField]
	private float notifsHideDelay; //Field offset: 0x50
	[SerializeField]
	private UILabel checkPointZoneKillMobsLabel; //Field offset: 0x58
	[Header("Timer")]
	[SerializeField]
	private GameObject holderTimer; //Field offset: 0x60
	[SerializeField]
	private UILabel timeLabel; //Field offset: 0x68
	[SerializeField]
	private SimpleTweenePlayer tweenTimerScale; //Field offset: 0x70
	[SerializeField]
	private GameObject tweenTimerLastMinute; //Field offset: 0x78
	[SerializeField]
	private UILabel timeLabelLastMinute; //Field offset: 0x80
	[SerializeField]
	[Tooltip("In seconds")]
	private Int32[] timerScaleThresholds; //Field offset: 0x88
	private readonly StringBuilder 丑丛丁丗丑丄丑丙丗; //Field offset: 0x90
	private KeyValuePair<Int32, String> 丘东与世丏丌丂丞丄; //Field offset: 0x98
	private int 万丁丝且丝且下丅业; //Field offset: 0xA8
	private float 丄丕丌丅丌丄丙丙丟; //Field offset: 0xAC
	private bool 丐上丅丏丑丐丐业丙; //Field offset: 0xB0
	private float 丒业丗丕一三且丝上; //Field offset: 0xB4

	internal float 不下丛七丛丅不丁丐
	{
		internal set { } //Length: 9
	}

	public int 专世丅丞不丕丘丈不
	{
		 get { } //Length: 187
	}

	public InGameGUIPart_Campaign_LoopBreak_campaign5() { }

	public void ActivateTargetsCount() { }

	private void Awake() { }

	public void DeactivateTargetsCount() { }

	public int get_LapTimeMili() { }

	public void SetTargets(int 专三丒东不丌丏丞丟) { }

	public void ShowRun() { }

	public void StartTimer(int 与丝丞丙且上丁丞丌) { }

	private void Update() { }

	[IteratorStateMachine(typeof(丏丗七丏丛上丟上丏))]
	private IEnumerator 下上丈世不万一丁丑(SimpleTweenePlayer 与丑业上七丈丐丛丑) { }

	internal void 丐丒不丆丑专丅一下(float 丒丂丐丘丂三丅丐丕) { }

	private string 丟丆上且东丞丙不下(int 且世丁丐丞丄东世丗) { }

}
