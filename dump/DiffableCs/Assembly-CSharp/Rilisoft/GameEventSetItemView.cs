namespace Rilisoft;

internal class GameEventSetItemView : MonoBehaviour, 丒东丒丙下与丘丙丝<GameEventItem, Int32, 丁丄丈丑丈世七丏三>, 丅丆上与丘丒丈下丆<GameEventSetItemView>
{
	internal enum 丁丄丈丑丈世七丏三 : int
	{
		Normal = 0,
		Excluded = 1,
		ExcludedWithRollback = 2,
		Dropped = 3,
		Selected = 4,
	}

	[CompilerGenerated]
	private sealed class 下丕与丄业丘三丅丙 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventSetItemView <>4__this; //Field offset: 0x20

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
		public 下丕与丄业丘三丅丙(int <>1__state) { }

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

	[SerializeField]
	[丟世世三下一七丆丄]
	private int _containerId; //Field offset: 0x20
	private Nullable<Boolean> 丟一丏与丂丕下一丐; //Field offset: 0x24
	[SerializeField]
	[丟世世三下一七丆丄]
	private 丁丄丈丑丈世七丏三 _state; //Field offset: 0x28
	private Coroutine 丏万与丁丁丁丆专丌; //Field offset: 0x30
	[CompilerGenerated]
	private GameEventItem <丏丐丙专丘丂上丒万>k__BackingField; //Field offset: 0x38
	private Vector3 丕七与丝丘上与丛七; //Field offset: 0x40
	[CompilerGenerated]
	private Action<GameEventSetItemView> 业丑丄东丄不丞丅丕; //Field offset: 0x50
	[SerializeField]
	private UIBasicSprite _texture; //Field offset: 0x58
	[SerializeField]
	protected UILabel _nameLabel; //Field offset: 0x60
	[SerializeField]
	protected UILabel _countLabel; //Field offset: 0x68
	[SerializeField]
	protected UISprite _bgSprite; //Field offset: 0x70
	private Color 丞东上丁丗丛丝且丌; //Field offset: 0x78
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

	public override event Action<GameEventSetItemView> 业丑丄东丄不丞丅丕
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public private override int 一丒丕丁丝世丘丒丝
	{
		 get { } //Length: 4
		private set { } //Length: 4
	}

	public override 丁丄丈丑丈世七丏三 三丄丄丝上丒丐专丄
	{
		 get { } //Length: 4
		 set { } //Length: 583
	}

	public override bool 丐东东不不丌不丞丅
	{
		 get { } //Length: 84
		 set { } //Length: 277
	}

	protected UIBasicSprite 世丕丁七丞丑丗丐丒
	{
		 get { } //Length: 107
	}

	public private override GameEventItem 业三下丁不丌丏且东
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public GameEventSetItemView() { }

	[CompilerGenerated]
	public override void add_Clicked(Action<GameEventSetItemView> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public override GameEventItem get_Context() { }

	public override 丁丄丈丑丈世七丏三 get_CurrentState() { }

	public override bool get_LastDropped() { }

	public override int get_Parameter() { }

	public void OnClick() { }

	private void OnDisable() { }

	public void PlayItemChangeAnimation() { }

	[CompilerGenerated]
	public override void remove_Clicked(Action<GameEventSetItemView> 丒丂丐丘丂三丅丐丕) { }

	public override void set_CurrentState(丁丄丈丑丈世七丏三 丒丂丐丘丂三丅丐丕) { }

	public override void set_LastDropped(bool 丒丂丐丘丂三丅丐丕) { }

	public override void Setup(GameEventItem 丅且下丛一丏世丗不, int 上丅丒丏一不丈不不, 丁丄丈丑丈世七丏三 丞丁丆丏丛且丄丛万) { }

	private void Update() { }

	private void 丄丐专业丌丈丟丕丒(int 丒丂丐丘丂三丅丐丕) { }

	protected UIBasicSprite 下专丆丙丟丑丈丁且() { }

	[CompilerGenerated]
	private void 丝丛万一一专丛丐一(GameEventItem 丒丂丐丘丂三丅丐丕) { }

	[IteratorStateMachine(typeof(下丕与丄业丘三丅丙))]
	private IEnumerator 丞丆与丂丈丘三丈丏() { }

}
