namespace Rilisoft;

public class BankShopViewGuiElement : GuiElementBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<UISprite> <>9__29_2; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 上业丗一丑丄丅丗专(UISprite s) { }

	}

	public enum 上下丏丆上一一下七 : int
	{
		Shop = 0,
		Bank = 1,
	}

	[SerializeField]
	private bool _openBankByClick; //Field offset: 0x30
	[SerializeField]
	private PrefabHandler _prefabHandler; //Field offset: 0x38
	[Header("settings")]
	[SerializeField]
	private 上下丏丆上一一下七 _viewType; //Field offset: 0x40
	[SerializeField]
	public bool HideButtons; //Field offset: 0x44
	[SerializeField]
	public bool InteractionEnabled; //Field offset: 0x45
	public bool ShowCoins; //Field offset: 0x46
	public bool ShowPixelBucks; //Field offset: 0x47
	[Header("Only used when ShowTickets = true, shows event gui, not ticket gui")]
	public bool ShowEventCurrency; //Field offset: 0x48
	public bool ShowOnlyEventCurrency; //Field offset: 0x49
	public bool ShowTickets; //Field offset: 0x4A
	[SerializeField]
	public bool X3Enabled; //Field offset: 0x4B
	[SerializeField]
	public string desiredCurrency; //Field offset: 0x50
	[CompilerGenerated]
	private BankShopView <七丏丕业丄丝丐丗丘>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private bool <七不七三丗丆下世丈>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private EventHandler 丗丟丟丛丐世一且丈; //Field offset: 0x68

	internal event EventHandler 丗丟丟丛丐世一且丈
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal 上下丏丆上一一下七 丅丅丈一上丟业七丞
	{
		internal get { } //Length: 4
		internal set { } //Length: 4
	}

	internal BankShopView 丅东丐且丂丁丄丆丁
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public virtual bool 丗世丑丛下丁丑丐丌
	{
		 get { } //Length: 35
	}

	private bool 东上一业丐三丌与上
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public BankShopViewGuiElement() { }

	public virtual bool get_IsVisible() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	[CompilerGenerated]
	internal void 丁与丏丟专七丘丛丏(EventHandler 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal BankShopView 丁东丒丙不丌丕丅丟() { }

	[CompilerGenerated]
	private void 七丄丙丁丂丗且丛上(ButtonHandler 丕且丞丄丄下丑专丅) { }

	[CompilerGenerated]
	private void 丌且丝丟且上丝丑下(ButtonHandler 丕且丞丄丄下丑专丅) { }

	[CompilerGenerated]
	private bool 不下丆丄丘丆一丘丅() { }

	[CompilerGenerated]
	private void 不不丄丑万丏三丕丁(bool 丒丂丐丘丂三丅丐丕) { }

	internal void 丒丝专下专丐丛丛专() { }

	protected virtual void 且与丏丞丏与丗丈丕() { }

	[CompilerGenerated]
	internal void 丕丁丗丑丏且业且丒(EventHandler 丒丂丐丘丂三丅丐丕) { }

	private void 世业业七丈丙且不丞(object 丈丌与东不丁丌丏东, EventArgs 丞丕丘七丄丟丞丘丌) { }

	internal 上下丏丆上一一下七 丘丟丄丂丌丗丑七与() { }

	internal void 丙丄且不丟丂丟丑丆(上下丏丆上一一下七 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 丛丁不不丄丒丝三丄(BankShopView 丒丂丐丘丂三丅丐丕) { }

	protected virtual void 丝业丒与丗业世世丄() { }

}
