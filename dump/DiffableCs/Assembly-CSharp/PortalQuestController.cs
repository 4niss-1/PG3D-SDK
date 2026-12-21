//Type is in global namespace

public class PortalQuestController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__19_0; //Field offset: 0x8
		public static Func<PortalQuestList, 丘丏丕丒三上三且万> <>9__20_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal 丘丏丕丒三上三且万 丕与丏丛丕丆七丄丂(PortalQuestList list) { }

		internal void 丛七三丐丘下丁丂世() { }

	}

	[CompilerGenerated]
	private sealed class 丂丗东丁丑丈丆丛下 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PortalQuestController <>4__this; //Field offset: 0x20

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
		public 丂丗东丁丑丈丆丛下(int <>1__state) { }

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
	private sealed class 丐不业丗七丐且丛上
	{
		public Random random; //Field offset: 0x10

		public 丐不业丗七丐且丛上() { }

		internal int 丗东丒丛专丘世三七(PortalQuestList _) { }

	}

	[CompilerGenerated]
	private sealed class 业丆丌丂一丂丂业丐 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameObject overlay; //Field offset: 0x20
		public PortalQuestController <>4__this; //Field offset: 0x28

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
		public 业丆丌丂一丂丂业丐(int <>1__state) { }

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

	private const float 丐世东丕丈丂一丑丁; //Field offset: 0x0
	private const int 丂丗与下丁丕丛丆丅; //Field offset: 0x0
	private const string 丄与不万万丑一丟丈; //Field offset: 0x0
	public static bool HasMistake; //Field offset: 0x0
	[SerializeField]
	private string _correctOverlayPath; //Field offset: 0x20
	[SerializeField]
	private string _wrongOverlayPath; //Field offset: 0x28
	[SerializeField]
	private List<PortalQuestList> _portalQuestLists; //Field offset: 0x30
	[SerializeField]
	private List<QuestDecalHolders> _decalHolders; //Field offset: 0x38
	[SerializeField]
	private bool _randomizePortals; //Field offset: 0x40
	[SerializeField]
	private bool _showArrowAfterFinalPortal; //Field offset: 0x41
	private List<PortalQuestList> 丈丏一万丂丙丘丁世; //Field offset: 0x48
	private PortalQuestList 上万丑一且东丒丞丝; //Field offset: 0x50
	private GameObject 专丞丄专丛世丛丈丅; //Field offset: 0x58
	private GameObject 丈丌且专三丞丐上丄; //Field offset: 0x60
	private Coroutine 业丗丝丟世专丂七丘; //Field offset: 0x68
	private int 丒丙丏业业不七丝丟; //Field offset: 0x70

	public PortalQuestController() { }

	private void Awake() { }

	public void EnterTrigger(PortalQuestList 丝与不三丘丙不下与) { }

	public void EnterWrongTrigger() { }

	private void OnEnable() { }

	private void 丅世业丈万三丐一丟(GameObject 丑丄丈丒三丄一东专) { }

	[IteratorStateMachine(typeof(业丆丌丂一丂丂业丐))]
	private IEnumerator 万万世丛丙丘丝丘下(GameObject 丑丄丈丒三丄一东专) { }

	private void 丙丁且丁丅丝丌丑丙() { }

	[IteratorStateMachine(typeof(丂丗东丁丑丈丆丛下))]
	private IEnumerator 丛丁丌丅丒丏丙丗丏() { }

}
