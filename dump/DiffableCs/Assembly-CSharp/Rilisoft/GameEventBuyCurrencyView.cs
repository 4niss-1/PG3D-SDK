namespace Rilisoft;

public class GameEventBuyCurrencyView : MonoBehaviour, 丄丅三丁丆丐专一丌<丁不一丒丂丗丆东丂>, 丛与丆丘世丅丌丛丄
{
	private IDisposable 丆丟丄丗丌东业不上; //Field offset: 0x20
	[CompilerGenerated]
	private 丁不一丒丂丗丆东丂 <世丐丗丁丛一下丝上>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private List<GameEventCurrencyView> _views; //Field offset: 0x30
	[CompilerGenerated]
	private Action 世丐丈丅丆万业丟丘; //Field offset: 0x38
	[CompilerGenerated]
	private Action<GameCurrencyData> 丕丒丄丛七丑一丝丐; //Field offset: 0x40

	public event Action<GameCurrencyData> 丕丒丄丛七丑一丝丐
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action 世丐丈丅丆万业丟丘
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public 丁不一丒丂丗丆东丂 丄一万三不东丒丂东
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool 丕三与丂丂万下丏丝
	{
		 get { } //Length: 35
	}

	public GameEventBuyCurrencyView() { }

	[CompilerGenerated]
	public void add_OnHide(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void add_OnPurchaseSelected(Action<GameCurrencyData> 丁丗世下七丒丑丏丒) { }

	public bool get___InterfaceEnabled() { }

	[CompilerGenerated]
	public 丁不一丒丂丗丆东丂 get_Context() { }

	public void Hide() { }

	protected virtual void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void remove_OnHide(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void remove_OnPurchaseSelected(Action<GameCurrencyData> 丁丗世下七丒丑丏丒) { }

	public void Setup(丁不一丒丂丗丆东丂 丒专丐不丌丄丙丆丂) { }

	public void Show(丁不一丒丂丗丆东丂 丙丝丗丄东一下丐东) { }

	public void U_Hide() { }

	private void 丂丞专丏万三丞专且(GameEventCurrencyView 业不丛且与丞下下丐) { }

	[CompilerGenerated]
	private void 丞丕万下丅丘丐一东(丁不一丒丂丗丆东丂 丁丗世下七丒丑丏丒) { }

}
