//Type is in global namespace

public class ObjectListEnabler : PGBehaviour
{
	internal class ObjectListEntry
	{
		public float delay; //Field offset: 0x10
		public GameObject gameObject; //Field offset: 0x18

		public ObjectListEntry(float 世专丏丘丌下业与丄, GameObject 丒丑丈丞丐丗丁不不) { }

	}

	[CompilerGenerated]
	private sealed class 上且丞丁万专丛丝上
	{
		public GameObject gameObject; //Field offset: 0x10

		public 上且丞丁万专丛丝上() { }

		internal bool 下丟业丕业丈丕丅七(ObjectListEntry x) { }

	}

	[CompilerGenerated]
	private sealed class 丝丏丙丌三丙丕一万 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ObjectListEnabler <>4__this; //Field offset: 0x20
		private Enumerator<ObjectListEntry> <>7__wrap1; //Field offset: 0x28
		private ObjectListEntry <entry>5__3; //Field offset: 0x40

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
		public 丝丏丙丌三丙丕一万(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 业丝一丆丅丟不东一() { }

	}

	[CompilerGenerated]
	private Action 下丑一丌丘下丂下丌; //Field offset: 0x50
	[CompilerGenerated]
	private Action 七与丅万丂丝丒丟丟; //Field offset: 0x58
	[CompilerGenerated]
	private Action 丝丒丝丂丅丄丛丘万; //Field offset: 0x60
	public bool looped; //Field offset: 0x68
	public float loopDelay; //Field offset: 0x6C
	public bool executeOnStart; //Field offset: 0x70
	public bool executeOnEnable; //Field offset: 0x71
	public List<ObjectListEntry> objectList; //Field offset: 0x78
	private Coroutine 丘丟丌丒世丞丂丌丘; //Field offset: 0x80

	public event Action 七与丅万丂丝丒丟丟
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action 下丑一丌丘下丂下丌
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action 丝丒丝丂丅丄丛丘万
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public ObjectListEnabler() { }

	[CompilerGenerated]
	public void add_onBegin(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void add_onEnable(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void add_onFinish(Action 丒丂丐丘丂三丅丐丕) { }

	public void AddObject(float 世专丏丘丌下业与丄, GameObject 丒丑丈丞丐丗丁不不) { }

	public void Begin() { }

	public void ClearList() { }

	public void DisableAll() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void remove_onBegin(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void remove_onEnable(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void remove_onFinish(Action 丒丂丐丘丂三丅丐丕) { }

	public void Removebject(GameObject 丒丑丈丞丐丗丁不不) { }

	private void Start() { }

	private void 一丒万丕一丑万万丐(ObjectListEntry 丅丈丒丗三上丗丝万) { }

	[IteratorStateMachine(typeof(丝丏丙丌三丙丕一万))]
	private IEnumerator 丅丂丑七三丈丁丘丐() { }

	private void 丏东丕丆丏丌丟丈不() { }

	private void 丐丄上下丗丐丗下丞(ObjectListEntry 丅丈丒丗三上丗丝万) { }

}
