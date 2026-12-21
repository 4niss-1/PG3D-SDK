namespace Rilisoft;

public abstract class FortItemSceneViewBase : MonoBehaviour, 丛丝东丈七丁丄上世
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Renderer, Boolean> <>9__37_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丙丛丄一丂丈丏丏下(Renderer r) { }

	}

	[CompilerGenerated]
	private sealed class 业丌丆专业丟丈丅丒 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FortItemSceneViewBase <>4__this; //Field offset: 0x20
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
		public 业丌丆专业丟丈丅丒(int <>1__state) { }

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
	protected FortCraftController 丒上丁且与丆三丞丙; //Field offset: 0x20
	[SerializeField]
	[Tooltip("Объекты которые нужно скрывать при крафте")]
	private List<GameObject> _disableIfCrafting; //Field offset: 0x28
	private bool 且丗七上丂丙丈丈上; //Field offset: 0x30
	private 上丙丄丙丌丂世丌三 丙丏丟丞丕丏丟不丙; //Field offset: 0x38
	private 丒丛丒丈丈丕丟丑业 丂世丟丅丝一丆业丐; //Field offset: 0x40
	protected Dictionary<Renderer, Material[]> 丂丁丟丁业丐丆世丙; //Field offset: 0x48
	[CompilerGenerated]
	private Nullable<Boolean> <世丑丁丂丅丈丁丐下>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private List<Renderer> <丛一丙七丁丆丟丒一>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private bool <世七丗丂丟三业一丂>k__BackingField; //Field offset: 0x60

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

	public 丒丛丒丈丈丕丟丑业 丅丘三丅丙与丌丑且
	{
		 get { } //Length: 4
	}

	protected private Nullable<Boolean> 上丕丄丂丅丟且专丄
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public override 上丙丄丙丌丂世丌三 上丙丄丙丌丂世丌三
	{
		 get { } //Length: 5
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

	protected FortItemSceneViewBase() { }

	public override 上丙丄丙丌丂世丌三 get_FortItem() { }

	[CompilerGenerated]
	public override bool get_IsCrafting() { }

	public override bool get_IsSelected() { }

	public 丒丛丒丈丈丕丟丑业 get_Slot() { }

	public override void Hide() { }

	public override void Kill() { }

	public override void Kill(bool 世专丟丌丏下七丙丙) { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public override void set_IsCrafting(bool 丒丂丐丘丂三丅丐丕) { }

	public override void set_IsSelected(bool 丒丂丐丘丂三丅丐丕) { }

	public override void Setup(Transform 丘与与丌丕一丙丂且, FortCraftController 丕丌七丞下丙丞丅丐, 上丙丄丙丌丂世丌三 丂丛且丒且丈上不东, 丒丛丒丈丈丕丟丑业 丟丈业一东世上七丐 = 0) { }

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

	[IteratorStateMachine(typeof(业丌丆专业丟丈丅丒))]
	private IEnumerator 业丆一丞丞不丌丈上() { }

	[CompilerGenerated]
	protected Nullable<Boolean> 业世丙世丛丒丒丂一() { }

	[CompilerGenerated]
	protected List<Renderer> 东丂世丛上东与丙专() { }

}
