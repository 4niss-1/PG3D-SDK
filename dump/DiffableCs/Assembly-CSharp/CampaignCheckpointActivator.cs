//Type is in global namespace

internal sealed class CampaignCheckpointActivator : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丟丅丘丅丐七丙下丘 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CampaignCheckpointActivator <>4__this; //Field offset: 0x20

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
		public 丟丅丘丅丐七丙下丘(int <>1__state) { }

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

	public static CampaignCheckpointActivator Instance; //Field offset: 0x0
	public List<CampaignTriggerArea> TriggerAreas; //Field offset: 0x50
	private CampaignTriggerArea 业丝业七上上丌丏丁; //Field offset: 0x58
	private InGameGUIPart_Campaign_LoopBreak_campaign5 丞丆丒且丈上万丟丛; //Field offset: 0x60

	public CampaignCheckpointActivator() { }

	private void Awake() { }

	public void OnMobKilled() { }

	public void SetCurrentArrea(CampaignTriggerArea 丌不上丙丗丌丒业不) { }

	private void Start() { }

	[IteratorStateMachine(typeof(丟丅丘丅丐七丙下丘))]
	private IEnumerator 丐丂业丏世东东丛丛() { }

}
