namespace Rilisoft;

public class BonusData
{
	internal class EventCurrencyData
	{
		public int Count; //Field offset: 0x10
		public GameEventType EventType; //Field offset: 0x14

		public EventCurrencyData() { }

	}

	internal enum 丆东丞丗丟丆下世丏 : int
	{
		Unknown = 0,
		Currency = 1,
		Weapons = 2,
		Pets = 3,
		Leprechaunt = 4,
		Gadgets = 5,
		GameEvent = 6,
		Offer = 7,
		TryGun = 8,
		ClientUpdateInfo = 9,
		Recomendation = 10,
		Vip = 11,
		EventCurrency = 12,
		Wears = 13,
		LobbyItems = 14,
		RecommendClan = 15,
		Parts = 16,
		Offerwall = 17,
		RecomendLobbyBundles = 18,
		FortParts = 19,
		Multiplier = 20,
		RecommendDuels = 21,
		Mix = 22,
		Royale = 23,
		BattlePass = 24,
		BattlePassCurrency = 25,
		EventStore = 26,
		CharactersManagement = 27,
		NovicePromotion = 28,
		TierBundle = 29,
		ChangeLog = 30,
	}

	[CompilerGenerated]
	private sealed class 业丒万东丈一丅丂丘
	{
		public Nullable<GameEventType> eventType; //Field offset: 0x10

		public 业丒万东丈一丅丂丘() { }

		internal bool 丕丌上丄丂丈丝与丄(EventCurrencyData d) { }

	}

	private List<BonusData> _subBonuses; //Field offset: 0x10
	public string Action; //Field offset: 0x18
	public string Procreator; //Field offset: 0x20
	public int BattlePassCurrency; //Field offset: 0x28
	public string BonusId; //Field offset: 0x30
	public int Coins; //Field offset: 0x38
	public int DetailsCount; //Field offset: 0x3C
	public string DetailsItemId; //Field offset: 0x40
	public long EndTime; //Field offset: 0x48
	public List<EventCurrencyData> EventCurrencies; //Field offset: 0x50
	public int FortItemDetails; //Field offset: 0x58
	public string FortItemDetailsTag; //Field offset: 0x60
	public int FullPack; //Field offset: 0x68
	public List<String> Gadgets; //Field offset: 0x70
	public 业丕丆三丁丏丒且丒 GameEvent; //Field offset: 0x78
	public int Gems; //Field offset: 0x80
	public bool IsGems; //Field offset: 0x84
	public bool IsTypePack; //Field offset: 0x85
	public string Key; //Field offset: 0x88
	public string LeprechaunCurrency; //Field offset: 0x90
	public int LeprechaunDays; //Field offset: 0x98
	public int LeprechaunPerDay; //Field offset: 0x9C
	public List<String> LobbyItems; //Field offset: 0xA0
	public 丗丞丙丟且上丒与丗 Offer; //Field offset: 0xA8
	public OfferModule OfferModule; //Field offset: 0xB0
	public string PetId; //Field offset: 0xB8
	public decimal Profit; //Field offset: 0xC0
	public int Quantity; //Field offset: 0xD0
	public List<String> Royales; //Field offset: 0xD8
	public int ShowedEnd; //Field offset: 0xE0
	public int ShowedPack; //Field offset: 0xE4
	public long StartTime; //Field offset: 0xE8
	public 丆东丞丗丟丆下世丏 Type; //Field offset: 0xF0
	public int VipSeconds; //Field offset: 0xF4
	public int WeaponDetails; //Field offset: 0xF8
	public string WeaponDetailsTag; //Field offset: 0x100
	public string WeaponId; //Field offset: 0x108
	public List<String> Wears; //Field offset: 0x110
	[CompilerGenerated]
	private Dictionary<String, Object> <RawData>k__BackingField; //Field offset: 0x118

	public int End
	{
		 get { } //Length: 133
	}

	public int Pack
	{
		 get { } //Length: 199
	}

	public private Dictionary<String, Object> RawData
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private List<BonusData> SubBonuses
	{
		 get { } //Length: 5
		private set { } //Length: 13
	}

	public BonusData() { }

	public BonusData(Dictionary<String, Object> 丆丕东丛万业丗业下) { }

	public int get_End() { }

	public int get_Pack() { }

	[CompilerGenerated]
	public Dictionary<String, Object> get_RawData() { }

	public List<BonusData> get_SubBonuses() { }

	[CompilerGenerated]
	private void set_RawData(Dictionary<String, Object> 丒丂丐丘丂三丅丐丕) { }

	private void set_SubBonuses(List<BonusData> 丒丂丐丘丂三丅丐丕) { }

	public void 万下丈丈丈丕丒七与(Dictionary<String, Object> 丘东丂丙下业下丄丏, bool 丞丂上丂丅丅与东三 = false) { }

	private void 丌不丁丏丂丟不丌下() { }

	internal static T 丘丆丘不丐七东丄丁(Dictionary<String, Object> 丘丞丏下且丛丒上丈, string 丂不万丛不且七且一) { }

}
