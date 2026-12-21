//Type is in global namespace

public class CraftNewItemWindowController : BaseWindowController
{
	[CompilerGenerated]
	private sealed class 丅丗丙丗专丘三下丕
	{
		public string itemId; //Field offset: 0x10
		public CategoryNames category; //Field offset: 0x18
		public Texture texture; //Field offset: 0x20

		public 丅丗丙丗专丘三下丕() { }

		internal void 丛丅东丟丙丕丅且丄(ParticleSystem p) { }

		internal void 丟专业业丏不三丙七(UILabel l) { }

	}

	[CompilerGenerated]
	private sealed class 万下丆丟丙七专丁一 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delay; //Field offset: 0x20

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
		public 万下丆丟丙七专丁一(int <>1__state) { }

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
	private sealed class 上东下七上丛丏一东
	{
		public 一丟丙与丝丛不丈且 itemBase; //Field offset: 0x10
		public Texture texture; //Field offset: 0x18

		public 上东下七上丛丏一东() { }

		internal void 丛丅东丟丙丕丅且丄(ParticleSystem p) { }

		internal void 丟专业业丏不三丙七(UILabel l) { }

	}

	public static CraftNewItemWindowController Instance; //Field offset: 0x0
	[SerializeField]
	private ParticleSystem[] particles; //Field offset: 0x28
	[SerializeField]
	private UIBasicSprite icon; //Field offset: 0x30
	public UILabel[] itemName; //Field offset: 0x38

	public CraftNewItemWindowController() { }

	protected virtual void Awake() { }

	public void Setup(string 丅丅丈东三丈且东世, CategoryNames 丌丌下一丒不丒丌业) { }

	[IteratorStateMachine(typeof(万下丆丟丙七专丁一))]
	private IEnumerator 下丌丑丌丅专且专丒(float 世专丏丘丌下业与丄) { }

	internal static CraftNewItemWindowController 下丘丕万丕丒丁丏三(一丟丙与丝丛不丈且 丙丑三丅丅专丕丒业, Transform 上丈丛丕丙三丆下丙, string 世丗丈三丒七丛丕下, int 丒丑三且下万丂三丆 = 100500) { }

	internal void 丘丅业丅不丑丟丗丟(一丟丙与丝丛不丈且 丙丑三丅丅专丕丒业) { }

}
