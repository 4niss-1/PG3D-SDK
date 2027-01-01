namespace Rilisoft;

internal class GameEventSetItemView : MonoBehaviour, 一下上东七丕丑丗丏<GameEventItem, int, 且丕丗丏一丝丄丟丛>, 丁丅丝一与丈上丄专<GameEventSetItemView>
{
	public enum 且丕丗丏一丝丄丟丛
	{
		Normal = 0,
		Excluded = 1,
		ExcludedWithRollback = 2,
		Dropped = 3,
		Selected = 4,
	}

	[CompilerGenerated]
	private sealed class 丞丙三三世丕丁丂专 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventSetItemView <>4__this; //Field offset: 0x20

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
		public 丞丙三三世丕丁丂专(int <>1__state) { }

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

	[SerializeField]
	[三且丅丄专丈且丂丂]
	private int _containerId; //Field offset: 0x20
	private Nullable<bool> 丙万丞业万丐一丒丟; //Field offset: 0x24
	[SerializeField]
	[三且丅丄专丈且丂丂]
	private 且丕丗丏一丝丄丟丛 _state; //Field offset: 0x28
	private Coroutine 丂与丑世丆且丛丟丆; //Field offset: 0x30
	[CompilerGenerated]
	private GameEventItem <世丐丗丁丛一下丝上>k__BackingField; //Field offset: 0x38
	private Vector3 世丝万丒丏丘丐丂与; //Field offset: 0x40
	[CompilerGenerated]
	private Action<GameEventSetItemView> 下丕丑丑业且一丛丘; //Field offset: 0x50
	[SerializeField]
	private UIBasicSprite _texture; //Field offset: 0x58
	[SerializeField]
	protected UILabel _nameLabel; //Field offset: 0x60
	[SerializeField]
	protected UILabel _countLabel; //Field offset: 0x68
	[SerializeField]
	protected UISprite _bgSprite; //Field offset: 0x70
	private Color 世丅丗丆东丐丅与七; //Field offset: 0x78
	[SerializeField]
	protected UISprite _raritySprite; //Field offset: 0x88
	[SerializeField]
	protected GameObject _excludedIndicator; //Field offset: 0x90
	[SerializeField]
	protected GameObject _excludedCancel; //Field offset: 0x98
	[SerializeField]
	protected GameObject _wonIndicator; //Field offset: 0xA0
	[SerializeField]
	public UIWidget _selectorIndicator; //Field offset: 0xA8
	[SerializeField]
	protected GameObject _lastDroppedIndicator; //Field offset: 0xB0
	[SerializeField]
	protected GameObject _gearsIndicator; //Field offset: 0xB8
	[SerializeField]
	protected GameObject _gemsIndicator; //Field offset: 0xC0
	[SerializeField]
	protected GameObject _coinsIndicator; //Field offset: 0xC8
	[SerializeField]
	protected GameObject _changeItemIndicator; //Field offset: 0xD0
	[SerializeField]
	protected float _changeAnimationPlayingTime; //Field offset: 0xD8

	public event Action<GameEventSetItemView> 下丕丑丑业且一丛丘
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public GameEventItem 丄一万三不东丒丂东
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public virtual bool 丆世世且丙专丟丏丆
	{
		 get { } //Length: 84
		 set { } //Length: 277
	}

	public virtual 且丕丗丏一丝丄丟丛 丈世丆上丝丄丞一万
	{
		 get { } //Length: 4
		 set { } //Length: 583
	}

	protected UIBasicSprite 丛丟东世丈三不上丘
	{
		 get { } //Length: 107
	}

	public int 东业丛丛不上丐丈与
	{
		 get { } //Length: 4
		private set { } //Length: 4
	}

	public GameEventSetItemView() { }

	[CompilerGenerated]
	public void add_Clicked(Action<GameEventSetItemView> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public GameEventItem get_Context() { }

	public virtual 且丕丗丏一丝丄丟丛 get_CurrentState() { }

	public virtual bool get_LastDropped() { }

	public int get_Parameter() { }

	public void OnClick() { }

	private void OnDisable() { }

	public void PlayItemChangeAnimation() { }

	[CompilerGenerated]
	public void remove_Clicked(Action<GameEventSetItemView> 丁丗世下七丒丑丏丒) { }

	public virtual void set_CurrentState(且丕丗丏一丝丄丟丛 丁丗世下七丒丑丏丒) { }

	public virtual void set_LastDropped(bool 丁丗世下七丒丑丏丒) { }

	public virtual void Setup(GameEventItem 丒专丐不丌丄丙丆丂, int 丟丅七下丞丝丈丝丟, 且丕丗丏一丝丄丟丛 丏丆丂丙丂丑丐丅丆) { }

	private void Update() { }

	protected UIBasicSprite 丄丈上万丞世万丄丘() { }

	[IteratorStateMachine(typeof(丞丙三三世丕丁丂专))]
	private IEnumerator 丕七与且东丛万丄东() { }

	private void 丞上一七丒七丒丗万(int 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private void 丞丕万下丅丘丐一东(GameEventItem 丁丗世下七丒丑丏丒) { }

}
