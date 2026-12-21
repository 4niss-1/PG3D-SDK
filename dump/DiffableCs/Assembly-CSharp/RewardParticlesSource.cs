//Type is in global namespace

internal class RewardParticlesSource : PGBehaviour
{
	public class Settings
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
	private sealed class 七三丅丟且不丕丒下 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public RewardParticlesSource <>4__this; //Field offset: 0x20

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
		public 七三丅丟且不丕丒下(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丟丝三下丞丞专丏丈 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public RewardParticlesSource <>4__this; //Field offset: 0x20
		private float <currentEmmitDelay>5__2; //Field offset: 0x28
		private int <allEmmitedParticlesCount>5__3; //Field offset: 0x2C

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
		public 丟丝三下丞丞专丏丈(int <>1__state) { }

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

	[CompilerGenerated]
	private static Action<RewardParticlesSource> 丗丂且丟丈丘丆下不; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<RewardParticlesSource> 不丛丁丏世与不七下; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<RewardParticlesSource> 不与丁丛丌丁丟专丗; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<RewardParticlesSource> 丙丂世业世丛丆丐丁; //Field offset: 0x18
	[CompilerGenerated]
	private static Action<RewardParticlesSource> 丟丐上丅丅丆丏世丟; //Field offset: 0x20
	[SerializeField]
	internal SimpleTweenePlayer playOnEmmit; //Field offset: 0x50
	[SerializeField]
	internal PGPlaySound soundOnPlay; //Field offset: 0x58
	private RewardParticlesReceiver 丅丒丂丄丙丒世丈丌; //Field offset: 0x60
	private 七丗丛丁丗与三不万 世丆丆丑丐丌三且丝; //Field offset: 0x68
	[SerializeField]
	private MiniPoolMonoBehaviour particlesPool; //Field offset: 0xA8
	[SerializeField]
	private GameObject countHolder; //Field offset: 0xB0
	[SerializeField]
	private UILabel countLabel; //Field offset: 0xB8
	[SerializeField]
	private float showCountTime; //Field offset: 0xC0
	private bool 丛丒东一丂丆东丗世; //Field offset: 0xC4
	private Settings 丞丝丌世世丂丐丂丈; //Field offset: 0xC8
	private List<RewardParticle> 一丄专七七世丛万丆; //Field offset: 0xD0
	private float 万专丗东丝丏丏万丘; //Field offset: 0xD8
	private Coroutine 丏专丗丒丈丕业丈丈; //Field offset: 0xE0
	private Transform 东丆丒且丞万丘丄丘; //Field offset: 0xE8
	private int 丗丗丒三丂丆丒三丙; //Field offset: 0xF0
	private Coroutine 丁业丘丄上世三丒丄; //Field offset: 0xF8
	private int 丏万丗丂一与下丟世; //Field offset: 0x100

	internal static event Action<RewardParticlesSource> 不与丁丛丌丁丟专丗
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal static event Action<RewardParticlesSource> 不丛丁丏世与不七下
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal static event Action<RewardParticlesSource> 丗丂且丟丈丘丆下不
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	internal static event Action<RewardParticlesSource> 丙丂世业世丛丆丐丁
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal static event Action<RewardParticlesSource> 丟丐上丅丅丆丏世丟
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal 七丗丛丁丗与三不万 七丗丛丁丗与三不万
	{
		internal get { } //Length: 41
	}

	internal bool 七丘丘丟丅不万世丈
	{
		internal get { } //Length: 8
	}

	internal RewardParticlesReceiver 下丒丟丑上丒丒与且
	{
		internal get { } //Length: 5
	}

	public RewardParticlesSource() { }

	private void OnDisable() { }

	[CompilerGenerated]
	internal static void 丄七丗丘丂与丘丗与(Action<RewardParticlesSource> 丒丂丐丘丂三丅丐丕) { }

	internal bool 丅业与且东万丛专七() { }

	[CompilerGenerated]
	internal static void 下七丈丘丕丌与三与(Action<RewardParticlesSource> 丒丂丐丘丂三丅丐丕) { }

	[IteratorStateMachine(typeof(七三丅丟且不丕丒下))]
	private IEnumerator 下与万丘丟与丌一丁() { }

	[IteratorStateMachine(typeof(丟丝三下丞丞专丏丈))]
	private IEnumerator 下丏七丙丟下丘丏世() { }

	internal RewardParticlesReceiver 下丐丟丏下丐一丏世() { }

	[CompilerGenerated]
	internal static void 不不丝丏丑丄世业下(Action<RewardParticlesSource> 丒丂丐丘丂三丅丐丕) { }

	internal 七丗丛丁丗与三不万 与丝丟东万且一丛不() { }

	private void 丏丂丝丕丘三业丟丗() { }

	[CompilerGenerated]
	internal static void 丑丑丑且丟世丗世上(Action<RewardParticlesSource> 丒丂丐丘丂三丅丐丕) { }

	private void 丗丁不丟丄三且不丛() { }

	[CompilerGenerated]
	internal static void 且丑丒丝丂丟下不丂(Action<RewardParticlesSource> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static void 丕丞世丞且丟丙丂丝(Action<RewardParticlesSource> 丒丂丐丘丂三丅丐丕) { }

	private void 丕丟专下丘上东业且() { }

	[CompilerGenerated]
	internal static void 丘三丙丈业丄下丁丗(Action<RewardParticlesSource> 丒丂丐丘丂三丅丐丕) { }

	internal void 业丌上与丆东丒丅丌(七丗丛丁丗与三不万 丂丐与丑下丒丁世丆, RewardParticlesReceiver 丌丁业丙丒东且丆丌, Settings 三东丄三一且丈专丄, Transform 上专与丘丙丂不丏丐 = null) { }

	[CompilerGenerated]
	internal static void 业丒丕丕丐世与世且(Action<RewardParticlesSource> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static void 丛与丑上丒世丗丟东(Action<RewardParticlesSource> 丒丂丐丘丂三丅丐丕) { }

	private void 丛与世且下一一丌丛() { }

	private void 丛丕万丐业一三三业() { }

	private void 丝丆下丏丆丛丑业万() { }

	private void 丝丑丗丕三丕七丈专() { }

	[CompilerGenerated]
	internal static void 丝丙与丘丛丌丏七三(Action<RewardParticlesSource> 丒丂丐丘丂三丅丐丕) { }

}
