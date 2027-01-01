namespace Rilisoft;

public abstract class LobbyItemSceneViewBase : MonoBehaviour, 丒一丐与丅丞丅丆丝
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Renderer, bool> <>9__34_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丘丞丗不丆丐与丈东(Renderer r) { }

	}

	[CompilerGenerated]
	private sealed class 与丒三三丅东三三丛 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LobbyItemSceneViewBase <>4__this; //Field offset: 0x20
		private WaitForSeconds <waitForSeconds>5__2; //Field offset: 0x28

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
		public 与丒三三丅东三三丛(int <>1__state) { }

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

	private static Material 业不万丙东下丕业丙; //Field offset: 0x0
	[SerializeField]
	[Tooltip("Объекты которые нужно скрывать при крафте")]
	private List<GameObject> _disableIfCrafting; //Field offset: 0x20
	private bool 丟丏丐东专东丒不丕; //Field offset: 0x28
	private 业丘丕一丂万与丑下 丕丟世东专且丗丞三; //Field offset: 0x30
	protected Dictionary<Renderer, Material[]> 下丅下万丟下丅且一; //Field offset: 0x38
	[CompilerGenerated]
	private Nullable<bool> <丐丕丅七丛东丆丂丞>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private List<Renderer> <丌丗丏丕丂丁丟东丙>k__BackingField; //Field offset: 0x48
	public bool notUnload; //Field offset: 0x50
	[CompilerGenerated]
	private bool <东一丞丁丕丗丏丘东>k__BackingField; //Field offset: 0x51

	protected abstract GameObject 一丅一丗且丈业三下
	{
		 get { } //Length: 0
	}

	protected List<Renderer> 一丘丟丙三世上丅三
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	protected Nullable<bool> 丁丆丛丘丑丑丝万业
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public bool 万丄丑七丑丑丟丙业
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	private static Material 丒丕专七与七丙丙不
	{
		 get { } //Length: 239
	}

	public bool 且丛丅与丘丒且丈业
	{
		 get { } //Length: 5
		 set { } //Length: 23
	}

	public 业丘丕一丂万与丑下 业丘丕一丂万与丑下
	{
		 get { } //Length: 5
	}

	protected LobbyItemSceneViewBase() { }

	[CompilerGenerated]
	public bool get_IsCrafting() { }

	public bool get_IsSelected() { }

	public 业丘丕一丂万与丑下 get_LobbyItem() { }

	public virtual void Hide() { }

	public virtual void Kill() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void set_IsCrafting(bool 丁丗世下七丒丑丏丒) { }

	public void set_IsSelected(bool 丁丗世下七丒丑丏丒) { }

	public virtual void Setup(Transform 丐业业丝丈不丛丘丏, 业丘丕一丂万与丑下 丂一丈七丈丂且丂丑) { }

	public virtual void UpdateView() { }

	[CompilerGenerated]
	protected Nullable<bool> 三世一丗丈东丑与下() { }

	protected virtual void 下丛上专丆且丗万丕() { }

	[CompilerGenerated]
	private void 丌丛一丒丂丁丞丟丙(Nullable<bool> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private void 与丆不丙丆丗丝与不(List<Renderer> 丁丗世下七丒丑丏丒) { }

	protected void 丏丝三专下丟业丞专() { }

	protected virtual void 丐一丗世一上下丏东() { }

	[CompilerGenerated]
	protected List<Renderer> 且三且不丏丙专丈丅() { }

	[IteratorStateMachine(typeof(与丒三三丅东三三丛))]
	private IEnumerator 丛丒丘丈丌丅丒丒且() { }

	protected virtual void 东七万不七上丛一丆() { }

	private static Material 东丒东东丞丛东丘上() { }

	protected abstract GameObject 丝丗业业且且丞下丐() { }

}
