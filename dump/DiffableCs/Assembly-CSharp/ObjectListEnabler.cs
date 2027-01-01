//Type is in global namespace

public class ObjectListEnabler : PGBehaviour
{
	public class ObjectListEntry
	{
		public float delay; //Field offset: 0x10
		public GameObject gameObject; //Field offset: 0x18

		public ObjectListEntry(float 东丄三丑丁丁丌丏丙, GameObject 丕下且丘丄丏丌丄丈) { }

	}

	[CompilerGenerated]
	private sealed class 丁丏丌一丗七且业丄
	{
		public GameObject gameObject; //Field offset: 0x10

		public 丁丏丌一丗七且业丄() { }

		internal bool 世丙丆丐七东业丆不(ObjectListEntry x) { }

	}

	[CompilerGenerated]
	private sealed class 丌丂丒丒业业丝丕丂 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ObjectListEnabler <>4__this; //Field offset: 0x20
		private Enumerator<ObjectListEntry> <>7__wrap1; //Field offset: 0x28
		private ObjectListEntry <entry>5__3; //Field offset: 0x40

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
		public 丌丂丒丒业业丝丕丂(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

		private void 丝丁下丗东丅丆业丘() { }

	}

	[CompilerGenerated]
	private Action 丌与丄丒丙丒下三丈; //Field offset: 0x50
	[CompilerGenerated]
	private Action 丐丒丑七丙丟丁世丗; //Field offset: 0x58
	[CompilerGenerated]
	private Action 丑不三丅丞专丅丕丟; //Field offset: 0x60
	public bool looped; //Field offset: 0x68
	public float loopDelay; //Field offset: 0x6C
	public bool executeOnStart; //Field offset: 0x70
	public bool executeOnEnable; //Field offset: 0x71
	public List<ObjectListEntry> objectList; //Field offset: 0x78
	private Coroutine 一丅业丛万丅丄上七; //Field offset: 0x80

	public event Action 丌与丄丒丙丒下三丈
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action 丐丒丑七丙丟丁世丗
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action 丑不三丅丞专丅丕丟
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public ObjectListEnabler() { }

	[CompilerGenerated]
	public void add_onBegin(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void add_onEnable(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void add_onFinish(Action 丁丗世下七丒丑丏丒) { }

	public void AddObject(float 东丄三丑丁丁丌丏丙, GameObject 丕下且丘丄丏丌丄丈) { }

	public void Begin() { }

	public void ClearList() { }

	public void DisableAll() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void remove_onBegin(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void remove_onEnable(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void remove_onFinish(Action 丁丗世下七丒丑丏丒) { }

	public void Removebject(GameObject 丕下且丘丄丏丌丄丈) { }

	private void Start() { }

	private void 丆丘世三专丒丏丛与(ObjectListEntry 万三下不丌丁下与下) { }

	private void 丕万丗丙东与业丟三(ObjectListEntry 万三下不丌丁下与下) { }

	[IteratorStateMachine(typeof(丌丂丒丒业业丝丕丂))]
	private IEnumerator 丕丈丂下丝一丙丞丝() { }

	private void 丞丘万丛与丄丛东丙() { }

}
