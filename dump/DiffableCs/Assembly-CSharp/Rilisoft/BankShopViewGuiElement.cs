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

		internal void 丏丗丛丂万万丝万丌(UISprite s) { }

	}

	internal enum 且丗丛丌专丞丌丝丁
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
	private 且丗丛丌专丞丌丝丁 _viewType; //Field offset: 0x40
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
	private BankShopView <世丕与下东且万万万>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private bool <丌丏丈丌七丕世丗丒>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private EventHandler 与丟专一丒丑丌丄上; //Field offset: 0x68

	internal event EventHandler 与丟专一丒丑丌丄上
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	internal 且丗丛丌专丞丌丝丁 丁丄丞业丕世丝丈丆
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	internal BankShopView 专七丕丞丈丕三东丞
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private bool 专丞东丈丏丘万丆丒
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override bool 丗丛七世东丅丅不丒
	{
		 get { } //Length: 35
	}

	public BankShopViewGuiElement() { }

	public override bool get_IsVisible() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	protected override void 一丈万丐丝业且专丅() { }

	internal void 丁丑丁丄上丁世丒东(且丗丛丌专丞丌丝丁 丁丗世下七丒丑丏丒) { }

	private void 丁丙丞业丐丞丛专上(object 丄世下七丄丏丟下丗, EventArgs 业丂丟业丕丗上丑丂) { }

	internal void 丆一专丝丒丗丄世一() { }

	[CompilerGenerated]
	private void 三丑丐丑一丄丝丂丏(BankShopView 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 上丁丆丘丑丑丏七业(EventHandler 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private bool 下不丁丟业丄三业丆() { }

	[CompilerGenerated]
	internal BankShopView 不丅上东业丗丒业丁() { }

	internal 且丗丛丌专丞丌丝丁 专丐丄丁丘不世丆丆() { }

	protected override void 丗专下下丌三世丝三() { }

	[CompilerGenerated]
	private void 丘万丛下丂丌一世丙(ButtonHandler 丞与一丛丒丏丟丑丏) { }

	[CompilerGenerated]
	private void 丙不万七丐且东七丘(bool 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private void 丙业丅丘与下丈丕三(ButtonHandler 丞与一丛丒丏丟丑丏) { }

	[CompilerGenerated]
	internal void 丟不丛丟丗丁万丝丅(EventHandler 丁丗世下七丒丑丏丒) { }

}
