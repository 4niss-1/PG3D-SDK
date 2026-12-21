//Type is in global namespace

internal sealed class LobbyButton : PGBehaviour
{
	public enum 丄丏丆丏七丂丝丒丛 : int
	{
		None = 0,
		Active = 1,
		NotActive = 2,
		Locked = 3,
		Disabled = 4,
		LockedByResources = 5,
	}

	public enum 丙一丞一丄不业七专 : int
	{
		None = 0,
		Armory = 1,
		MainStore = 2,
		EventRoulette = 3,
		EventChests = 4,
		Clans = 5,
		Tournament = 6,
		TaskBook = 7,
		Settings = 8,
		MailBox = 9,
		Friends = 10,
		Profile = 11,
		Vip = 12,
		Gems = 13,
		Free = 14,
		GooglePlay = 15,
		ConnectScene = 16,
		DevConsole = 17,
		BattlePass = 18,
		DevEventHub = 19,
		Arena = 20,
		ExtremeRun = 21,
		PixelGun3D = 22,
		Campaign = 23,
		Craft = 24,
		PixelPass = 25,
		AutoTest = 26,
		AssetBundles = 27,
		CardRoulette = 28,
		EventHub = 30,
		ConfrontationEventV2Merch = 31,
		PG3DMerch = 32,
		EventSpace = 33,
		TaskHub = 34,
		Socials = 35,
		ConnectSceneB = 36,
		FastBattleB = 37,
		Aghanim = 38,
	}

	[CompilerGenerated]
	private static Action<丙一丞一丄不业七专> 丛下丛三丄世丄世丆; //Field offset: 0x0
	[SerializeField]
	private bool updateViewOnEnable; //Field offset: 0x50
	[SerializeField]
	private GameObject common_Holder; //Field offset: 0x58
	[SerializeField]
	private GameObject state_Active; //Field offset: 0x60
	[SerializeField]
	private GameObject state_NotActive; //Field offset: 0x68
	[SerializeField]
	private GameObject state_Locked; //Field offset: 0x70
	[SerializeField]
	private GameObject state_Disabled; //Field offset: 0x78
	[SerializeField]
	private GameObject state_LockedByResources; //Field offset: 0x80
	[SerializeField]
	private AssetBundlesStateMonitorView resourcesMonitorView; //Field offset: 0x88
	[SerializeField]
	private lockedOnProgressUI lockedUI; //Field offset: 0x90
	[SerializeField]
	private LobbyButtonHint hintUI; //Field offset: 0x98
	[SerializeField]
	private GuiNotification _adsChestGuiNotification; //Field offset: 0xA0
	[SerializeField]
	private UIBasicSprite additinalIcon; //Field offset: 0xA8
	[SerializeField]
	private 丙一丞一丄不业七专 _buttonType; //Field offset: 0xB0
	[SerializeField]
	private GameObject _rewardGameModeContainer; //Field offset: 0xB8
	private 丄丏丆丏七丂丝丒丛 上丅东下丆丗丞专丁; //Field offset: 0xC0
	private 七丅丅且专七丈丗丙 丂丛丐万丝丂上丛丏; //Field offset: 0xC8

	internal static event Action<丙一丞一丄不业七专> 丛下丛三丄世丄世丆
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	internal 七丅丅且专七丈丗丙 七丅丅且专七丈丗丙
	{
		internal get { } //Length: 160
	}

	internal int 丆上一丄不丂一与丆
	{
		internal get { } //Length: 45
	}

	internal 丙一丞一丄不业七专 丙丗七丝一丘一下丄
	{
		internal get { } //Length: 7
	}

	internal bool 丝丈三丘东一专专丐
	{
		internal get { } //Length: 13
	}

	internal 丄丏丆丏七丂丝丒丛 丝三丄世丁不丗丐丅
	{
		internal get { } //Length: 7
	}

	public LobbyButton() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_Click() { }

	internal int 七且下七丆专丅上丄() { }

	private void 丆专丈丗不东与上丆() { }

	internal 七丅丅且专七丈丗丙 丆专丌丗丏丘与丛丘() { }

	private void 万丈丘丛丕丞与专丘() { }

	private void 丈丄丕丗丞业丙丑丛() { }

	private void 三与七且业丁丈丒丌(object 丈丌与东不丁丌丏东, 不丄丟丐丙丘丈丕丟 世与丄不丕上世丄丆) { }

	[CompilerGenerated]
	internal static void 下丏丘丆东丌丑世且(Action<丙一丞一丄不业七专> 丒丂丐丘丂三丅丐丕) { }

	private void 下丗丞丝丆丂丞专丝() { }

	[CompilerGenerated]
	internal static void 下丛丕丙丁业万丙丄(Action<丙一丞一丄不业七专> 丒丂丐丘丂三丅丐丕) { }

	internal void 丒丝专下专丐丛丛专() { }

	internal bool 专万丁丅丈与七东丌() { }

	internal 丙一丞一丄不业七专 丙丝丝七丐东专不专() { }

	private void 业专丌丆丁下丑丆丈() { }

	internal bool 业丗上丏丏丑丒丑丄() { }

	internal 丄丏丆丏七丂丝丒丛 丝与万万丛业且丐三() { }

}
