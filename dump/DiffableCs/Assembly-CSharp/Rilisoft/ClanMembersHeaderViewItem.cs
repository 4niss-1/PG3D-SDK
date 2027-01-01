namespace Rilisoft;

internal sealed class ClanMembersHeaderViewItem : DynamicWrapGridItem
{
	internal enum 丁丄丞业丕世丝丈丆
	{
		None = -1,
		WarScores = 0,
		Details = 1,
		Gems = 2,
		RankExperience = 3,
	}

	[CompilerGenerated]
	private sealed class 丌丅丘且丄丆丄下丁 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ClanMembersHeaderViewItem <>4__this; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x28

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
		public 丌丅丘且丄丆丄下丁(int <>1__state) { }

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

	public UILabel headerLabel; //Field offset: 0x30
	public UILabel countLabel; //Field offset: 0x38
	public UITexture icon; //Field offset: 0x40
	public 丁丄丞业丕世丝丈丆 type; //Field offset: 0x48
	[SerializeField]
	private UIBasicSprite _blinkBG; //Field offset: 0x50
	[SerializeField]
	private int _blinkIteration; //Field offset: 0x58
	[SerializeField]
	private Color _blinkColor; //Field offset: 0x5C
	private Coroutine 业专丆不一业与丑丙; //Field offset: 0x70
	private Color 丝丒丁一丞与丈丛丐; //Field offset: 0x78
	private int 与丛丟丁不且下丌专; //Field offset: 0x88

	public ClanMembersHeaderViewItem() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	public override void UpdateContent(object 丒丑丐丐丙三丙丐丅) { }

	private string 丆丗丈丛丈一丏丛一(丁丄丞业丕世丝丈丆 丝下专丂下与丛东丏) { }

	private void 丐一丐丅丙丏丅丈丑() { }

	[IteratorStateMachine(typeof(丌丅丘且丄丆丄下丁))]
	private IEnumerator 丐丒丛丞丞丄丆世丄() { }

	internal static 丁丄丞业丕世丝丈丆 丐专丛丛下业丙丏七(丁丄丞业丕世丝丈丆 丝下专丂下与丛东丏) { }

	internal void 世三丞丟丂世丂一丐() { }

	private string 丘且丌专丈丟丁与丘(丁丄丞业丕世丝丈丆 丝下专丂下与丛东丏) { }

	internal static 丁丄丞业丕世丝丈丆 业丂丌丒丆丝丌与丟(丁丄丞业丕世丝丈丆 丝下专丂下与丛东丏) { }

}
