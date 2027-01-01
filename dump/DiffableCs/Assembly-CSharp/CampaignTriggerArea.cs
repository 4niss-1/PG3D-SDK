//Type is in global namespace

internal sealed class CampaignTriggerArea : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丘丑丘丏丂丁丗丏丏 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CampaignTriggerArea <>4__this; //Field offset: 0x20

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
		public 丘丑丘丏丂丁丗丏丏(int <>1__state) { }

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

	public int targetNumber; //Field offset: 0x50
	public GameObject spawnZone; //Field offset: 0x58
	public GameObject checkpoint; //Field offset: 0x60
	private bool 丌世业丞丙下专上丞; //Field offset: 0x68
	private Action<CampaignTriggerArea> 丌丁且丞业七丛业一; //Field offset: 0x70
	private WatchForMobAndSpawn[] 丏上三丒下丟一丏丈; //Field offset: 0x78

	public CampaignTriggerArea() { }

	public void Init(Action<CampaignTriggerArea> 丞下丌丌丕丗丌丟丐) { }

	public void OnTriggerEnter(Collider 丈丒丘丒且且东一业) { }

	private void Start() { }

	private void Update() { }

	[IteratorStateMachine(typeof(丘丑丘丏丂丁丗丏丏))]
	private IEnumerator 业且万丘丙且与丁丑() { }

}
