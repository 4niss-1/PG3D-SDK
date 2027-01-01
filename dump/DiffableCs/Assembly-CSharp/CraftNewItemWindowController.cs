//Type is in global namespace

public class CraftNewItemWindowController : BaseWindowController
{
	[CompilerGenerated]
	private sealed class 丂专万且丁七专专与
	{
		public string itemId; //Field offset: 0x10
		public CategoryNames category; //Field offset: 0x18
		public Texture texture; //Field offset: 0x20

		public 丂专万且丁七专专与() { }

		internal void 丙丅丌丆世世丘七业(ParticleSystem p) { }

		internal void 丝专丞东丛专丘丕七(UILabel l) { }

	}

	[CompilerGenerated]
	private sealed class 丈下丙丕丆上世丕上
	{
		public 下丅上丐丆丁丄丒丗 itemBase; //Field offset: 0x10
		public Texture texture; //Field offset: 0x18

		public 丈下丙丕丆上世丕上() { }

		internal void 丙丅丌丆世世丘七业(ParticleSystem p) { }

		internal void 丝专丞东丛专丘丕七(UILabel l) { }

	}

	[CompilerGenerated]
	private sealed class 丐丄丆丅万上丝万与 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delay; //Field offset: 0x20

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
		public 丐丄丆丅万上丝万与(int <>1__state) { }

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

	public static CraftNewItemWindowController Instance; //Field offset: 0x0
	[SerializeField]
	private ParticleSystem[] particles; //Field offset: 0x28
	[SerializeField]
	private UIBasicSprite icon; //Field offset: 0x30
	public UILabel[] itemName; //Field offset: 0x38

	public CraftNewItemWindowController() { }

	protected override void Awake() { }

	public void Setup(string 丘专丙丟丌下丝丈丂, CategoryNames 万下专三丟丗与丒丗) { }

	internal void 丅丞与业世七丂万丂(下丅上丐丆丁丄丒丗 且丑丕丙万丝丑七丄) { }

	[IteratorStateMachine(typeof(丐丄丆丅万上丝万与))]
	private IEnumerator 下丆丟丏丞丈与一丁(float 东丄三丑丁丁丌丏丙) { }

	internal static CraftNewItemWindowController 丛丅丅下丆丐丆业丆(下丅上丐丆丁丄丒丗 且丑丕丙万丝丑七丄, Transform 丄丝丑东丞丆丈不丞, string 业丘丁且丝不丂上丟, int 丆丂且上一丘丒万丂 = 100500) { }

}
