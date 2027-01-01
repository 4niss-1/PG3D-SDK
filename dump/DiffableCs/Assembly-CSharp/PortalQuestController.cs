//Type is in global namespace

public class PortalQuestController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__19_0; //Field offset: 0x8
		public static Func<PortalQuestList, 万丙一不丝且丛丟丅> <>9__20_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal 万丙一不丝且丛丟丅 丅七丝丆万丁丟丞下(PortalQuestList list) { }

		internal void 丏一丟丌丙丞丑专一() { }

	}

	[CompilerGenerated]
	private sealed class 丄万丛丛丄丟丟丕丆
	{
		public Random random; //Field offset: 0x10

		public 丄万丛丛丄丟丟丕丆() { }

		internal int 东丐七上丆不丑一世(PortalQuestList _) { }

	}

	[CompilerGenerated]
	private sealed class 丘丆丗丅丝三丕丅与 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PortalQuestController <>4__this; //Field offset: 0x20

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
		public 丘丆丗丅丝三丕丅与(int <>1__state) { }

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
	private sealed class 丙丅七丁东与丏丞丝 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameObject overlay; //Field offset: 0x20
		public PortalQuestController <>4__this; //Field offset: 0x28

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
		public 丙丅七丁东与丏丞丝(int <>1__state) { }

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

	private const float 丈丈丗丁专丛丛丆丆; //Field offset: 0x0
	private const int 丄且丌业丝业不与丕; //Field offset: 0x0
	private const string 业下丏且丟下且丑丒; //Field offset: 0x0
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
	private List<PortalQuestList> 丟丄与丒七丅丈与且; //Field offset: 0x48
	private PortalQuestList 东丐下丌丐世不万丟; //Field offset: 0x50
	private GameObject 丗丒业丈丆丏丏丂七; //Field offset: 0x58
	private GameObject 丟丙丗丆丕丙下丘丂; //Field offset: 0x60
	private Coroutine 丟万东不专丞丁丌丌; //Field offset: 0x68
	private int 七丌东丆东丟丑业专; //Field offset: 0x70

	public PortalQuestController() { }

	private void Awake() { }

	public void EnterTrigger(PortalQuestList 丁丌丁下丞丛丘丄万) { }

	public void EnterWrongTrigger() { }

	private void OnEnable() { }

	private void 丁上丂上丂丐七丁丗(GameObject 世丌业丑丐三丒丘丈) { }

	[IteratorStateMachine(typeof(丘丆丗丅丝三丕丅与))]
	private IEnumerator 万丐丏丙丛丗东丒丛() { }

	[IteratorStateMachine(typeof(丙丅七丁东与丏丞丝))]
	private IEnumerator 丑丛一一丒丙丛丛上(GameObject 世丌业丑丐三丒丘丈) { }

	private void 且下丄且一上下丈丏() { }

}
