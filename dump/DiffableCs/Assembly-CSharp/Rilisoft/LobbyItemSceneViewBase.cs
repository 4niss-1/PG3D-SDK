namespace Rilisoft;

public abstract class LobbyItemSceneViewBase : MonoBehaviour, 丐丕万丘专世业丈丐
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Renderer, Boolean> <>9__34_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 三一且丄专专专与东(Renderer r) { }

	}

	[CompilerGenerated]
	private sealed class 不丘丆世丛上不下丞 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LobbyItemSceneViewBase <>4__this; //Field offset: 0x20
		private WaitForSeconds <waitForSeconds>5__2; //Field offset: 0x28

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
		public 不丘丆世丛上不下丞(int <>1__state) { }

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

	private static Material 一丑三丂不丟不万丐; //Field offset: 0x0
	[SerializeField]
	[Tooltip("Объекты которые нужно скрывать при крафте")]
	private List<GameObject> _disableIfCrafting; //Field offset: 0x20
	private bool 且丗七上丂丙丈丈上; //Field offset: 0x28
	private 丈丌丗丟万丄丐丛丗 丙丏丟丞丕丏丟不丙; //Field offset: 0x30
	protected Dictionary<Renderer, Material[]> 丂丁丟丁业丐丆世丙; //Field offset: 0x38
	[CompilerGenerated]
	private Nullable<Boolean> <世丑丁丂丅丈丁丐下>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private List<Renderer> <丛一丙七丁丆丟丒一>k__BackingField; //Field offset: 0x48
	public bool notUnload; //Field offset: 0x50
	[CompilerGenerated]
	private bool <世七丗丂丟三业一丂>k__BackingField; //Field offset: 0x51

	protected private List<Renderer> 丄丑东下丅且丞上丕
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	protected abstract GameObject 丅丏丙世不丐丑丝东
	{
		 get { } //Length: 0
	}

	public override 丈丌丗丟万丄丐丛丗 丈丌丗丟万丄丐丛丗
	{
		 get { } //Length: 5
	}

	protected private Nullable<Boolean> 上丕丄丂丅丟且专丄
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public override bool 下丄下万丂丁丈丕丅
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override bool 与三丈丅丈丄丟丝丏
	{
		 get { } //Length: 5
		 set { } //Length: 23
	}

	private static Material 丙东上下上丅专丆丟
	{
		private get { } //Length: 239
	}

	protected LobbyItemSceneViewBase() { }

	[CompilerGenerated]
	public override bool get_IsCrafting() { }

	public override bool get_IsSelected() { }

	public override 丈丌丗丟万丄丐丛丗 get_LobbyItem() { }

	public override void Hide() { }

	public override void Kill() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public override void set_IsCrafting(bool 丒丂丐丘丂三丅丐丕) { }

	public override void set_IsSelected(bool 丒丂丐丘丂三丅丐丕) { }

	public override void Setup(Transform 丘与与丌丕一丙丂且, 丈丌丗丟万丄丐丛丗 丂丛且丒且丈上不东) { }

	public override void UpdateView() { }

	protected override void 丁丙丞丞丛与丂一丗() { }

	[CompilerGenerated]
	private void 丂丗丄业丘一丁丐丁(Nullable<Boolean> 丒丂丐丘丂三丅丐丕) { }

	protected override void 七丒不丙七丂专丆七() { }

	protected void 丆不不丅万一丆丄不() { }

	private static Material 万丛丛且不不不丈专() { }

	protected abstract GameObject 上丆丐业业丙丙丁丘() { }

	[CompilerGenerated]
	private void 丐丄丗丂东七东丙丟(List<Renderer> 丒丂丐丘丂三丅丐丕) { }

	protected override void 丘一不不丘丏世丗丕() { }

	[IteratorStateMachine(typeof(不丘丆世丛上不下丞))]
	private IEnumerator 业丆一丞丞不丌丈上() { }

	[CompilerGenerated]
	protected Nullable<Boolean> 业世丙世丛丒丒丂一() { }

	[CompilerGenerated]
	protected List<Renderer> 东丂世丛上东与丙专() { }

}
