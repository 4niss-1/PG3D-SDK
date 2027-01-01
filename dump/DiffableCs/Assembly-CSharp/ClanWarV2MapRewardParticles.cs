//Type is in global namespace

internal sealed class ClanWarV2MapRewardParticles : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丅万丟丂丆丙且一丂, bool> <>9__9_0; //Field offset: 0x8
		public static Func<丅万丟丂丆丙且一丂, bool> <>9__9_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool 万丄丅且东丕丄丑丟(丅万丟丂丆丙且一丂 x) { }

		internal bool 丗丐上丕且万不与丁(丅万丟丂丆丙且一丂 x) { }

	}

	[CompilerGenerated]
	private sealed class 且丕丐丈下丁上丒上 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ClanWarV2MapRewardParticles <>4__this; //Field offset: 0x20
		public List<丅万丟丂丆丙且一丂> rewards; //Field offset: 0x28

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
		public 且丕丐丈下丁上丒上(int <>1__state) { }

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
	private RewardParticlesReceiver valorReceiver; //Field offset: 0x50
	[SerializeField]
	private RewardParticlesReceiver silverReceiver; //Field offset: 0x58
	[SerializeField]
	private Transform sourcesHolder; //Field offset: 0x60
	[SerializeField]
	private RewardParticlesSource valorSource; //Field offset: 0x68
	[SerializeField]
	private RewardParticlesSource silerSource; //Field offset: 0x70
	private Settings 丝丐丞世七不丌下丅; //Field offset: 0x78
	private Transform 丅丛上上丆丆丘丗上; //Field offset: 0x80
	private Coroutine 不丁东与丙丞不不业; //Field offset: 0x88

	public ClanWarV2MapRewardParticles() { }

	[IteratorStateMachine(typeof(且丕丐丈下丁上丒上))]
	private IEnumerator 七丅三丈万丝丑丏且(List<丅万丟丂丆丙且一丂> 下丘世丝丝丄且丁丁) { }

	private Vector3 业一世丆七丈一丂丈(Transform 且丐与丌丈丅丌且丗, Vector3 丄下丄下东丏丅丈世) { }

	internal void 丞丘万丛与丄丛东丙() { }

	internal Coroutine 丞丛下丁丆丁三三丕(Transform 丛丐丏丞专丛专丘万, List<丅万丟丂丆丙且一丂> 丗丄与丛丙丏丂不丆, Settings 丙丈三丘丄与丙丁东) { }

}
