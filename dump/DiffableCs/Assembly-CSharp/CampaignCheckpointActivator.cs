//Type is in global namespace

internal sealed class CampaignCheckpointActivator : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丅不丑丏丄丆丗丛不 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CampaignCheckpointActivator <>4__this; //Field offset: 0x20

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
		public 丅不丑丏丄丆丗丛不(int <>1__state) { }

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

	public static CampaignCheckpointActivator Instance; //Field offset: 0x0
	public List<CampaignTriggerArea> TriggerAreas; //Field offset: 0x50
	private CampaignTriggerArea 丑丟世丞且且丝丘专; //Field offset: 0x58
	private InGameGUIPart_Campaign_LoopBreak_campaign5 且丏丁七丁丆丑上丕; //Field offset: 0x60

	public CampaignCheckpointActivator() { }

	private void Awake() { }

	public void OnMobKilled() { }

	public void SetCurrentArrea(CampaignTriggerArea 丆丏三丙丗丌丌丘专) { }

	private void Start() { }

	[IteratorStateMachine(typeof(丅不丑丏丄丆丗丛不))]
	private IEnumerator 七丕丆丐丙丏万上丑() { }

}
