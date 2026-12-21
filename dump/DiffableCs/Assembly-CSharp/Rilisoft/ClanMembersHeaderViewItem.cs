namespace Rilisoft;

internal sealed class ClanMembersHeaderViewItem : DynamicWrapGridItem
{
	public enum 丅丅丈一上丟业七丞 : int
	{
		None = -1,
		WarScores = 0,
		Details = 1,
		Gems = 2,
		RankExperience = 3,
	}

	[CompilerGenerated]
	private sealed class 丌丝专下丏丏且七丛 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ClanMembersHeaderViewItem <>4__this; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x28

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
		public 丌丝专下丏丏且七丛(int <>1__state) { }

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

	public UILabel headerLabel; //Field offset: 0x30
	public UILabel countLabel; //Field offset: 0x38
	public UITexture icon; //Field offset: 0x40
	public 丅丅丈一上丟业七丞 type; //Field offset: 0x48
	[SerializeField]
	private UIBasicSprite _blinkBG; //Field offset: 0x50
	[SerializeField]
	private int _blinkIteration; //Field offset: 0x58
	[SerializeField]
	private Color _blinkColor; //Field offset: 0x5C
	private Coroutine 万万与三一世丆丟丞; //Field offset: 0x70
	private Color 且七丂丑三丒东丛丏; //Field offset: 0x78
	private int 丕丆丕丂丅丅丌丈丕; //Field offset: 0x88

	public ClanMembersHeaderViewItem() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	public virtual void UpdateContent(object 且三专不丗不丄下丙) { }

	internal static 丅丅丈一上丟业七丞 万丝丗三业不专丄与(丅丅丈一上丟业七丞 丟丆丆丐丝丙万丑且) { }

	internal static 丅丅丈一上丟业七丞 三丞上丅丑且万丙丈(丅丅丈一上丟业七丞 丟丆丆丐丝丙万丑且) { }

	private string 上丌丅丝不丄丏七一(丅丅丈一上丟业七丞 丟丆丆丐丝丙万丑且) { }

	[IteratorStateMachine(typeof(丌丝专下丏丏且七丛))]
	private IEnumerator 与世上丝丕丌丌丑不() { }

	private string 丐三丐丏万丕丂且丂(丅丅丈一上丟业七丞 丟丆丆丐丝丙万丑且) { }

	internal void 且丟一专丂三丌丛一() { }

	private void 丕丏丟世丑丈万丛丂() { }

}
