//Type is in global namespace

internal class RewardParticlesSource : PGBehaviour
{
	internal class Settings
	{
		public float emmitDelay; //Field offset: 0x10
		public float moveDelay; //Field offset: 0x14
		public float radius; //Field offset: 0x18
		public int maxPacticlesCount; //Field offset: 0x1C
		public float particlesSpeed; //Field offset: 0x20
		public float particlePositionDelta; //Field offset: 0x24

		public Settings() { }

	}

	[CompilerGenerated]
	private sealed class 丄七丄七丟丑丂丛且 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public RewardParticlesSource <>4__this; //Field offset: 0x20
		private float <currentEmmitDelay>5__2; //Field offset: 0x28
		private int <allEmmitedParticlesCount>5__3; //Field offset: 0x2C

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
		public 丄七丄七丟丑丂丛且(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 下业世丁丄三丝丛七 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public RewardParticlesSource <>4__this; //Field offset: 0x20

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
		public 下业世丁丄三丝丛七(int <>1__state) { }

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

	[CompilerGenerated]
	private static Action<RewardParticlesSource> 与丑丂七专丑丏丄专; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<RewardParticlesSource> 东东丘丘丞丟丕丆丛; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<RewardParticlesSource> 专丈丑丗与丌丟丟丘; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<RewardParticlesSource> 丝丄不不丛丏丟丙专; //Field offset: 0x18
	[CompilerGenerated]
	private static Action<RewardParticlesSource> 丆不七丆业丞世丆世; //Field offset: 0x20
	[SerializeField]
	internal SimpleTweenePlayer playOnEmmit; //Field offset: 0x50
	[SerializeField]
	internal PGPlaySound soundOnPlay; //Field offset: 0x58
	private RewardParticlesReceiver 世万上且丁丑七丌丑; //Field offset: 0x60
	private 丅万丟丂丆丙且一丂 丑丑丞丂丆丕丄三丛; //Field offset: 0x68
	[SerializeField]
	private MiniPoolMonoBehaviour particlesPool; //Field offset: 0xA8
	[SerializeField]
	private GameObject countHolder; //Field offset: 0xB0
	[SerializeField]
	private UILabel countLabel; //Field offset: 0xB8
	[SerializeField]
	private float showCountTime; //Field offset: 0xC0
	private bool 丐丛丅丐且丙丁丗丏; //Field offset: 0xC4
	private Settings 丝丐丞世七不丌下丅; //Field offset: 0xC8
	private List<RewardParticle> 万不丈丐丆丈丙世丏; //Field offset: 0xD0
	private float 业丏丄丙且丂丏丗丈; //Field offset: 0xD8
	private Coroutine 丅丐不东丕丌丞且业; //Field offset: 0xE0
	private Transform 丑丈丈丑丝七东下丘; //Field offset: 0xE8
	private int 东丂丞与丛专不与丁; //Field offset: 0xF0
	private Coroutine 不丁东与丙丞不不业; //Field offset: 0xF8
	private int 专丌丟丏丕丁丆丗丌; //Field offset: 0x100

	internal static event Action<RewardParticlesSource> 丆不七丆业丞世丆世
	{
		[CompilerGenerated]
		 add { } //Length: 223
		[CompilerGenerated]
		 remove { } //Length: 223
	}

	internal static event Action<RewardParticlesSource> 与丑丂七专丑丏丄专
	{
		[CompilerGenerated]
		 add { } //Length: 215
		[CompilerGenerated]
		 remove { } //Length: 215
	}

	internal static event Action<RewardParticlesSource> 专丈丑丗与丌丟丟丘
	{
		[CompilerGenerated]
		 add { } //Length: 223
		[CompilerGenerated]
		 remove { } //Length: 223
	}

	internal static event Action<RewardParticlesSource> 东东丘丘丞丟丕丆丛
	{
		[CompilerGenerated]
		 add { } //Length: 223
		[CompilerGenerated]
		 remove { } //Length: 223
	}

	internal static event Action<RewardParticlesSource> 丝丄不不丛丏丟丙专
	{
		[CompilerGenerated]
		 add { } //Length: 223
		[CompilerGenerated]
		 remove { } //Length: 223
	}

	internal 丅万丟丂丆丙且一丂 丅万丟丂丆丙且一丂
	{
		 get { } //Length: 41
	}

	internal bool 丒丝一七丂三七世丌
	{
		 get { } //Length: 8
	}

	internal RewardParticlesReceiver 东不丘一万丅丝与丘
	{
		 get { } //Length: 5
	}

	public RewardParticlesSource() { }

	private void OnDisable() { }

	private void 丂与世不丘丝丞丄丆() { }

	[IteratorStateMachine(typeof(丄七丄七丟丑丂丛且))]
	private IEnumerator 七丅三丈万丝丑丏且() { }

	private void 丅丁丛丂丝丛丞上丙() { }

	internal RewardParticlesReceiver 丆七七与丑业丐丏丗() { }

	[CompilerGenerated]
	internal static void 丆丈丂三丐世丘丙东(Action<RewardParticlesSource> 丁丗世下七丒丑丏丒) { }

	private void 上丗丂且与丌丑下丕() { }

	[CompilerGenerated]
	internal static void 丏七丌七与上一丌丝(Action<RewardParticlesSource> 丁丗世下七丒丑丏丒) { }

	internal 丅万丟丂丆丙且一丂 丏丝丈与丗专丏业丒() { }

	[CompilerGenerated]
	internal static void 丑丏三丛丘丂丂丆丐(Action<RewardParticlesSource> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal static void 丑丕一丕世丑丟丅丕(Action<RewardParticlesSource> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal static void 专且丝丄丞丘下世丛(Action<RewardParticlesSource> 丁丗世下七丒丑丏丒) { }

	private void 专丙丄丌业七上与万() { }

	[CompilerGenerated]
	internal static void 丗专丛与不丕丄丕丌(Action<RewardParticlesSource> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal static void 且专一丕七不下丝丘(Action<RewardParticlesSource> 丁丗世下七丒丑丏丒) { }

	private void 且丞丕丐丕世丄不专() { }

	internal bool 丕东丝丅丛专下下丟() { }

	[CompilerGenerated]
	internal static void 丘丞万丆业丌丏丟丆(Action<RewardParticlesSource> 丁丗世下七丒丑丏丒) { }

	[IteratorStateMachine(typeof(下业世丁丄三丝丛七))]
	private IEnumerator 丛丏七丞丏丒三东丅() { }

	private void 丛专下丐一丂丏下丁() { }

	[CompilerGenerated]
	internal static void 丛且丘丞丈业丏丛七(Action<RewardParticlesSource> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal static void 东丟专与不七与万丟(Action<RewardParticlesSource> 丁丗世下七丒丑丏丒) { }

	private void 丞丙丆且丞丁丒丂业() { }

	internal void 丞丛下丁丆丁三三丕(丅万丟丂丆丙且一丂 且丙上七世丐万且丂, RewardParticlesReceiver 上丆丞丟丑不丛丟丒, Settings 丙丈三丘丄与丙丁东, Transform 世万一丒丙东丐丝丗 = null) { }

}
