namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::TemplateEventsForB (219), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
[与丆一丟丌丑丄三丕(ConfigId::TemplateEvents (180), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 三丒东上丌丈丝丝丆
{
	public class 丂丂丈丅丑丆不丁丟
	{
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x10
		[JsonProperty("i")]
		internal 丅丂丈丄丆丟专丟万 EventId; //Field offset: 0x14
		[JsonProperty("sd")]
		internal DateTime StartDate; //Field offset: 0x20

		public 丂丂丈丅丑丆不丁丟() { }

	}

	public class 丂七丁丝丞丁下专丙
	{
		[JsonProperty("i")]
		internal 丅丂丈丄丆丟专丟万 Id; //Field offset: 0x10
		[JsonConverter(typeof(七丐丞丒业一一三世), new IL2CPP_TYPE_OBJECT[] {True})]
		[JsonProperty("r")]
		internal 七丗丛丁丗与三不万 Reward; //Field offset: 0x18
		[JsonConverter(typeof(七丐丞丒业一一三世), new IL2CPP_TYPE_OBJECT[] {True})]
		[JsonProperty("ar")]
		internal 七丗丛丁丗与三不万 AlternateReward; //Field offset: 0x58
		[JsonConverter(typeof(七丐丞丒业一一三世))]
		[JsonProperty("adr")]
		internal 七丗丛丁丗与三不万 AdditionalReward; //Field offset: 0x98
		[JsonProperty("xa", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 XPAmount; //Field offset: 0xD8
		[JsonConverter(typeof(七丐丞丒业一一三世), new IL2CPP_TYPE_OBJECT[] {True})]
		[JsonProperty("pr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 七丗丛丁丗与三不万 Price; //Field offset: 0xE0
		[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 Size; //Field offset: 0x120
		[JsonProperty("bl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 BuyLimit; //Field offset: 0x128
		[JsonProperty("dc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 万丛世且丄丗丗东丆 DropChance; //Field offset: 0x130
		[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool Cool; //Field offset: 0x144
		[JsonProperty("sp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool ShowInPreview; //Field offset: 0x145
		[JsonProperty("ip", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IsPremium; //Field offset: 0x146
		[JsonProperty("ci", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅丂丈丄丆丟专丟万> CellIds; //Field offset: 0x148
		[JsonProperty("coi", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 ColumnIndex; //Field offset: 0x150
		[JsonProperty("hr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool HideReward; //Field offset: 0x158
		[JsonProperty("ap", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool AutoPurchase; //Field offset: 0x159
		[JsonProperty("sl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool ShowLabel; //Field offset: 0x15A
		[JsonProperty("it", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IsTail; //Field offset: 0x15B

		public 丂七丁丝丞丁下专丙() { }

	}

	public sealed class 丂上七丑丏丛且一丗
	{
		internal readonly List<String> 丐一专不丁且且万丙; //Field offset: 0x10
		internal 七丗不丒业不丏上丙 丙专下万东丝丙不万; //Field offset: 0x18
		internal int 七东业万丟丅世丐上; //Field offset: 0x1C

		public 丂上七丑丏丛且一丗() { }

		private void 三丆丂七东与丘万三(string 丂丙丞丄丗丌丗丆业) { }

		private void 丏丌丏下万业丏丑丒(string 丂丙丞丄丗丌丗丆业) { }

		internal static 丂上七丑丏丛且一丗 东上丛专东丛丗丐丙(string 丂丙丞丄丗丌丗丆业) { }

	}

	public sealed class 丅业一上三丝丙且丆
	{
		[JsonProperty("ei")]
		internal 丅丂丈丄丆丟专丟万 EventId; //Field offset: 0x10
		[JsonProperty("ci")]
		internal 丅丂丈丄丆丟专丟万 CurrencyId; //Field offset: 0x18

		public 丅业一上三丝丙且丆() { }

	}

	public sealed class 丆东一丕丆丑丝与丌
	{
		[JsonProperty("i")]
		internal 丅丂丈丄丆丟专丟万 Id; //Field offset: 0x10
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 世下丙丛丄丑不丒一 AlgorithmType; //Field offset: 0x18
		[JsonProperty("ts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<业丝丂丄专丝丞丘丝> TaskSettings; //Field offset: 0x20

		public 丆东一丕丆丑丝与丌() { }

	}

	public sealed class 三专专丝东丏丂世丈
	{
		internal readonly List<七丗丛丁丗与三不万> 丗丑一丑丂七丟万世; //Field offset: 0x10
		internal readonly List<String> 丐一专不丁且且万丙; //Field offset: 0x18

		public 三专专丝东丏丂世丈() { }

		internal static 三专专丝东丏丂世丈 东上丛专东丛丗丐丙(string 丂丙丞丄丗丌丗丆业) { }

	}

	public class 上丟丄丂丄一丁丌丘
	{
		[JsonProperty("i")]
		internal 丅丂丈丄丆丟专丟万 EventId; //Field offset: 0x10
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丘万业世丂丛丌下与 Type; //Field offset: 0x18
		[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Style; //Field offset: 0x20
		[JsonProperty("l", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 LevelOpen; //Field offset: 0x28
		[JsonProperty("bl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 BannerLevelOpen; //Field offset: 0x30
		[JsonProperty("m", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅丂丈丄丆丟专丟万> MechanicIds; //Field offset: 0x38
		[JsonConverter(typeof(丄丆丏上且丟业与丅))]
		[JsonProperty("isd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 InfoStageDuration; //Field offset: 0x40
		[JsonConverter(typeof(丄丆丏上且丟业与丅))]
		[JsonProperty("acsd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 ActiveStageDuration; //Field offset: 0x48
		[JsonConverter(typeof(丄丆丏上且丟业与丅))]
		[JsonProperty("adsd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 AddedStageDuration; //Field offset: 0x50
		[JsonConverter(typeof(丄丆丏上且丟业与丅))]
		[JsonProperty("tp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 TimeUntilEndActiveStageForPopUp; //Field offset: 0x58
		[JsonProperty("mpn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string MainPrefabName; //Field offset: 0x60
		[JsonProperty("npn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string NotificationPrefabName; //Field offset: 0x68
		[JsonProperty("ipn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string InfoPrefabName; //Field offset: 0x70
		[JsonProperty("lbpn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string LobbyButtonPrefabName; //Field offset: 0x78
		[JsonProperty("lvpn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string LobbyViewPrefabName; //Field offset: 0x80
		[JsonProperty("lvpn1", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string LobbyViewAdditional1PrefabName; //Field offset: 0x88
		[JsonProperty("lvpn2", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string LobbyViewAdditional2PrefabName; //Field offset: 0x90
		[JsonProperty("rtm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 ReRollTasksCount; //Field offset: 0x98
		[JsonProperty("p")]
		internal List<丕丆上专业丑丄丑下> Progresses; //Field offset: 0xA0
		[JsonProperty("ta", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丆东一丕丆丑丝与丌> TaskAlgorithmSettings; //Field offset: 0xA8
		[JsonProperty("ms", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丒上业丌丏不丈业东> MechanicsSchedule; //Field offset: 0xB0
		[JsonProperty("nbe", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丒丁丗丝丛丝专世丟> NotificationBannerEnabled; //Field offset: 0xB8
		[JsonProperty("tfs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool HasTransitionFormStore; //Field offset: 0xC0
		[JsonProperty("tu", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string TimeUpdate; //Field offset: 0xC8
		[JsonConverter(typeof(丄丆丏上且丟业与丅))]
		[JsonProperty("ttco", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 TimeToCheckOutEvent; //Field offset: 0xD0
		[JsonProperty("ckc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int СongratulationKeysCount; //Field offset: 0xD8
		[JsonProperty("cmes", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅丟丌丑丆丗丘丂丘> CanMoveToEventStages; //Field offset: 0xE0
		[JsonProperty("slbs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅丟丌丑丆丗丘丂丘> ShowLobbyButtonStages; //Field offset: 0xE8
		[JsonProperty("slvs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅丟丌丑丆丗丘丂丘> ShowLobbyViewStages; //Field offset: 0xF0
		[JsonProperty("ecs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅丟丌丑丆丗丘丂丘> EnableCashbackStages; //Field offset: 0xF8
		[JsonConverter(typeof(七丐丞丒业一一三世))]
		[JsonProperty("ppop", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 七丗丛丁丗与三不万 PremiumPackOnePrice; //Field offset: 0x100
		[JsonProperty(PropertyName = "ppob", ItemConverterType = typeof(七丐丞丒业一一三世), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<七丗丛丁丗与三不万> PremiumPackOneBonus; //Field offset: 0x140
		[JsonProperty("ppos", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int PremiumPackOneSale; //Field offset: 0x148
		[JsonConverter(typeof(七丐丞丒业一一三世))]
		[JsonProperty("pptp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 七丗丛丁丗与三不万 PremiumPackTwoPrice; //Field offset: 0x150
		[JsonProperty(PropertyName = "pptb", ItemConverterType = typeof(七丐丞丒业一一三世), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<七丗丛丁丗与三不万> PremiumPackTwoBonus; //Field offset: 0x190
		[JsonProperty("ppts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int PremiumPackTwoSale; //Field offset: 0x198
		[JsonProperty("ppv", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 世丂丐丑七世一专丛 PremiumPassView; //Field offset: 0x19C
		[JsonProperty(PropertyName = "ppr", ItemConverterType = typeof(七丐丞丒业一一三世), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<七丗丛丁丗与三不万> PremiumPassRewards; //Field offset: 0x1A0
		[JsonProperty(PropertyName = "ppbr", ItemConverterType = typeof(七丐丞丒业一一三世), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<七丗丛丁丗与三不万> PremiumPassBasicBuyRewards; //Field offset: 0x1A8
		[JsonProperty(PropertyName = "ppar", ItemConverterType = typeof(七丐丞丒业一一三世), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<七丗丛丁丗与三不万> PremiumPassAdvancedBuyRewards; //Field offset: 0x1B0
		[JsonProperty("plml", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int PremiumLimitMultiplier; //Field offset: 0x1B8
		[JsonProperty("prml", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int PremiumRewardMultiplier; //Field offset: 0x1BC
		[JsonConverter(typeof(丄丆丏上且丟业与丅))]
		[JsonProperty("bnst", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 OfferNotificationStart; //Field offset: 0x1C0
		[JsonConverter(typeof(丄丆丏上且丟业与丅))]
		[JsonProperty("bnet", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 OfferNotificationEnd; //Field offset: 0x1C8
		[JsonProperty("onpi", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 OfferNotificationProgressId; //Field offset: 0x1D0
		[JsonProperty("onpcc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 OfferNotificationPurchasedCellsCount; //Field offset: 0x1D8
		[JsonConverter(typeof(七丐丞丒业一一三世))]
		[JsonProperty("bpop", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 七丗丛丁丗与三不万 BoosterPackOnePrice; //Field offset: 0x1E0
		[JsonProperty(PropertyName = "bpob", ItemConverterType = typeof(七丐丞丒业一一三世), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<七丗丛丁丗与三不万> BoosterPackOneBonus; //Field offset: 0x220
		[JsonProperty("bpos", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int BoosterPackOneSale; //Field offset: 0x228
		[JsonConverter(typeof(七丐丞丒业一一三世))]
		[JsonProperty("bptp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 七丗丛丁丗与三不万 BoosterPackTwoPrice; //Field offset: 0x230
		[JsonProperty(PropertyName = "bptb", ItemConverterType = typeof(七丐丞丒业一一三世), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<七丗丛丁丗与三不万> BoosterPackTwoBonus; //Field offset: 0x270
		[JsonProperty("bpts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int BoosterPackTwoSale; //Field offset: 0x278
		[JsonProperty("bml", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int BoosterMultiplier; //Field offset: 0x27C
		[JsonProperty("agra")]
		internal bool AutoGiveRewardInAddedStage; //Field offset: 0x280
		[JsonProperty(PropertyName = "mr", ItemConverterType = typeof(七丐丞丒业一一三世), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<七丗丛丁丗与三不万> MainRewards; //Field offset: 0x288
		[JsonProperty("sp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool ShowMainRewardsInPreview; //Field offset: 0x290
		[JsonProperty("sis", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丏丁丁三丁上丒万专> ShopItems; //Field offset: 0x298
		[JsonProperty(PropertyName = "ippr", ItemConverterType = typeof(七丐丞丒业一一三世), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<七丗丛丁丗与三不万> InfoPopupPreviewRewards; //Field offset: 0x2A0
		[JsonProperty("ppd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string PreviewPopupData; //Field offset: 0x2A8
		[JsonProperty("ppg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string PreviewPopupGift; //Field offset: 0x2B0
		[JsonProperty("lmaaec", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool LeaveMechanicsActiveAfterEventCompletion; //Field offset: 0x2B8
		[JsonProperty("lmp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool DisableMechanicsByProgress; //Field offset: 0x2B9
		[JsonProperty("cpdm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 CompletedProgressToDisableMechanics; //Field offset: 0x2BC
		[JsonConverter(typeof(七丐丞丒业一一三世))]
		[JsonProperty("btc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 七丗丛丁丗与三不万 TicketCurrency; //Field offset: 0x2C8
		[JsonConverter(typeof(七丐丞丒业一一三世))]
		[JsonProperty("bsc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 七丗丛丁丗与三不万 SelectorCurrency; //Field offset: 0x308
		[JsonProperty("bcc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 CounterCurrency; //Field offset: 0x348
		[JsonProperty("bshc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 ShopCurrency; //Field offset: 0x350
		[JsonProperty("lec", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 LinkedEventCurrency; //Field offset: 0x358
		[JsonProperty("lei", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 LinkedEventId; //Field offset: 0x360
		[JsonProperty("csrc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅业一上三丝丙且丆> CurrencySources; //Field offset: 0x368
		[JsonProperty("cmod", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<String> ColumnModules; //Field offset: 0x370
		[JsonProperty("hudc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<String> HudCurrencies; //Field offset: 0x378
		[JsonProperty("abtn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string ActionButton; //Field offset: 0x380
		[JsonProperty("abc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string ActionButtonCurrency; //Field offset: 0x388
		[JsonProperty("bhk", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string BottomHintKey; //Field offset: 0x390
		[JsonProperty("bhkm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string BottomHintKeyMainClaimed; //Field offset: 0x398
		[JsonProperty("bhka", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string BottomHintKeyAllClaimed; //Field offset: 0x3A0
		[JsonProperty("run", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 东丌丆丑丕七丕与下 Run; //Field offset: 0x3A8
		[JsonProperty("its", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IsTiedToSchedule; //Field offset: 0x3B0
		[JsonProperty("exs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 不丘丁上丞一丗丐丝 ExpSource; //Field offset: 0x3B4
		[JsonProperty("lxa", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 LapExpAmount; //Field offset: 0x3B8
		[JsonConverter(typeof(丄丆丏上且丟业与丅))]
		[JsonProperty("wrp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 WheelRefreshPeriod; //Field offset: 0x3C0
		[JsonProperty("wfw", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 WheelFirst; //Field offset: 0x3C8

		public 上丟丄丂丄一丁丌丘() { }

		internal 世丂丐丑七世一专丛 丗丛丘丄丛丆丞且万() { }

	}

	public sealed class 下丗丏三丆世且东万
	{
		[JsonProperty("n")]
		internal string PoolSheet; //Field offset: 0x10
		[JsonProperty("w")]
		internal List<且七丛丂丆丑丂七与> Weapons; //Field offset: 0x18

		public 下丗丏三丆世且东万() { }

	}

	public sealed class 丌丛丒业下一丐东丂
	{
		[JsonProperty("tc")]
		internal string RunTicketCurrency; //Field offset: 0x10
		[JsonConverter(typeof(丄丆丏上且丟业与丅))]
		[JsonProperty("rd")]
		internal 丅丂丈丄丆丟专丟万 RunDuration; //Field offset: 0x18
		[JsonProperty("wls")]
		internal 丅丂丈丄丆丟专丟万 WinLadderSize; //Field offset: 0x20
		[JsonProperty("lls")]
		internal 丅丂丈丄丆丟专丟万 LossLadderSize; //Field offset: 0x28
		[JsonConverter(typeof(七丐丞丒业一一三世))]
		[JsonProperty("wrr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 七丗丛丁丗与三不万 WinRunReward; //Field offset: 0x30
		[JsonProperty("fert", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string FreeEntryResetTime; //Field offset: 0x70
		[JsonProperty("gee", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool GemEntryEnabled; //Field offset: 0x78
		[JsonConverter(typeof(七丐丞丒业一一三世))]
		[JsonProperty("gep", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 七丗丛丁丗与三不万 GemEntryPrice; //Field offset: 0x80
		[JsonProperty("gem", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 万丛世且丄丗丗东丆 GemEntryMultiplier; //Field offset: 0xC0
		[JsonProperty("gel", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 GemEntryLimit; //Field offset: 0xD4
		[JsonProperty("sw")]
		internal 丅丂丈丄丆丟专丟万 SuccessWins; //Field offset: 0xDC
		[JsonProperty("oer", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 OfferEveryRuns; //Field offset: 0xE4
		[JsonProperty("odl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 OfferDailyLimit; //Field offset: 0xEC
		[JsonConverter(typeof(丄丆丏上且丟业与丅))]
		[JsonProperty("od", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 OfferDuration; //Field offset: 0xF4
		[JsonConverter(typeof(丄丆丏上且丟业与丅))]
		[JsonProperty("omut", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 OfferMinUseTime; //Field offset: 0xFC
		[JsonConverter(typeof(丄丆丏上且丟业与丅))]
		[JsonProperty("pt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 PlayoutTime; //Field offset: 0x104
		[JsonConverter(typeof(丄丆丏上且丟业与丅))]
		[JsonProperty("ct")]
		internal 丅丂丈丄丆丟专丟万 ClaimTime; //Field offset: 0x10C

		public 丌丛丒业下一丐东丂() { }

	}

	public sealed class 丏丁丁三丁上丒万专
	{
		[JsonProperty("i")]
		internal string Name; //Field offset: 0x10
		[JsonProperty("oi", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅丂丈丄丆丟专丟万> OfferIds; //Field offset: 0x18
		[JsonProperty("ubp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int UnlockByProgress; //Field offset: 0x20

		public 丏丁丁三丁上丒万专() { }

	}

	public sealed class 丏丏丞一且丛丏丟丘
	{
		[JsonProperty("o")]
		internal 丅丂丈丄丆丟专丟万 Order; //Field offset: 0x10
		[JsonProperty("t")]
		internal string WeaponType; //Field offset: 0x18
		[JsonProperty("sc")]
		internal 丅丂丈丄丆丟专丟万 ShowCount; //Field offset: 0x20
		[JsonProperty("ps")]
		internal string PoolSheet; //Field offset: 0x28

		public 丏丏丞一且丛丏丟丘() { }

	}

	public class 丐丂丌丏丈丟丈丄业
	{
		[JsonProperty("lt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丅丏万丑万七丘不 LockType; //Field offset: 0x10
		[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 IntParam; //Field offset: 0x14

		public 丐丂丌丏丈丟丈丄业() { }

	}

	public sealed class 丒上业丌丏不丈业东
	{
		[JsonProperty("i")]
		internal 丅丂丈丄丆丟专丟万 Id; //Field offset: 0x10
		[JsonProperty("sd")]
		internal DateTime StartDate; //Field offset: 0x18
		[JsonProperty("ed")]
		internal DateTime EndDate; //Field offset: 0x20

		public 丒上业丌丏不丈业东() { }

	}

	public class 丗丙丏丗三专丞丈丞
	{
		[JsonProperty("i")]
		internal 丅丂丈丄丆丟专丟万 Id; //Field offset: 0x10
		[JsonProperty("tx", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Texture; //Field offset: 0x18
		[JsonProperty("d", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Description; //Field offset: 0x20
		[JsonProperty("sp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool ShowProgress; //Field offset: 0x28
		[JsonProperty("as", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal GameTaskActionSettings ActionSettings; //Field offset: 0x30
		[JsonProperty("ts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 七七丗丝丝丛不七一 TransitionSettings; //Field offset: 0x38

		public 丗丙丏丗三专丞丈丞() { }

	}

	public sealed class 且七丛丂丆丑丂七与
	{
		[JsonProperty("i")]
		internal 丅丂丈丄丆丟专丟万 Id; //Field offset: 0x10
		[JsonProperty("w")]
		internal 丅丂丈丄丆丟专丟万 Weapon; //Field offset: 0x18
		[JsonProperty("sw", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 万丛世且丄丗丗东丆 StartWeight; //Field offset: 0x20
		[JsonProperty("g", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 万丛世且丄丗丗东丆 Growth; //Field offset: 0x34
		[JsonProperty("op", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string OfferPrice; //Field offset: 0x48

		public 且七丛丂丆丑丂七与() { }

	}

	public class 丕丆上专业丑丄丑下
	{
		[JsonProperty("i")]
		internal 丅丂丈丄丆丟专丟万 Id; //Field offset: 0x10
		[JsonProperty("t")]
		internal 丛丌与丝业丁专东丗 Type; //Field offset: 0x18
		[JsonProperty("so", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 StartOffset; //Field offset: 0x1C
		[JsonProperty("iso", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IgnoreStartOffsetByPremium; //Field offset: 0x24
		[JsonProperty("cu", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal decimal CashBackFromUSD; //Field offset: 0x28
		[JsonProperty("cg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal decimal CashBackFromGems; //Field offset: 0x38
		[JsonProperty("cc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal decimal CashBackFromCoins; //Field offset: 0x48
		[JsonProperty("cpp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal decimal CashBackFromPixelPassCurrency; //Field offset: 0x58
		[JsonConverter(typeof(七丐丞丒业一一三世))]
		[JsonProperty("ixp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 七丗丛丁丗与三不万 ItemForXP; //Field offset: 0x68
		[JsonProperty("apn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string AdsPointName; //Field offset: 0xA8
		[JsonProperty("apna", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string AdsPointNameForAnalytic; //Field offset: 0xB0
		[JsonProperty("apnc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string AdsPointNameForCell; //Field offset: 0xB8
		[JsonProperty("pm1", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 万丛世且丄丗丗东丆 PriceMultiplier1; //Field offset: 0xC0
		[JsonProperty("pm2", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 万丛世且丄丗丗东丆 PriceMultiplier2; //Field offset: 0xD4
		[JsonProperty("scs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool ShowCurrencyInStore; //Field offset: 0xE8
		[JsonConverter(typeof(七丐丞丒业一一三世), new IL2CPP_TYPE_OBJECT[] {True})]
		[JsonProperty("ocp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 七丗丛丁丗与三不万 OpenCellPrice; //Field offset: 0xF0
		[JsonConverter(typeof(七丐丞丒业一一三世), new IL2CPP_TYPE_OBJECT[] {True})]
		[JsonProperty("gp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 七丗丛丁丗与三不万 GemsOpenCellPrice; //Field offset: 0x130
		[JsonProperty("tgm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丐不丈丐下丒丝丈 ToGameMode; //Field offset: 0x170
		[JsonProperty("c")]
		internal List<丂七丁丝丞丁下专丙> Cells; //Field offset: 0x178
		[JsonProperty(PropertyName = "mr", ItemConverterType = typeof(七丐丞丒业一一三世), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<七丗丛丁丗与三不万> MainRewards; //Field offset: 0x180
		[JsonProperty(PropertyName = "mra", ItemConverterType = typeof(七丐丞丒业一一三世), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<七丗丛丁丗与三不万> MainRewardsAlternative; //Field offset: 0x188
		[JsonProperty("sp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool ShowMainRewardsInPreview; //Field offset: 0x190
		[JsonProperty("mrbu", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IsMainRewardBuyUnlimited; //Field offset: 0x191
		[JsonProperty(PropertyName = "isp", ItemConverterType = typeof(七丐丞丒业一一三世), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<七丗丛丁丗与三不万> ItemsShowInPreview; //Field offset: 0x198
		[JsonProperty("hwp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 七丁丅丟上丄丛丒世 HowItWorkPlace; //Field offset: 0x1A0
		[JsonConverter(typeof(七丐丞丒业一一三世))]
		[JsonProperty("ie", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 七丗丛丁丗与三不万 ItemExp; //Field offset: 0x1A8
		[JsonProperty("bo", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool Boost; //Field offset: 0x1E8
		[JsonConverter(typeof(七丐丞丒业一一三世))]
		[JsonProperty("ctx")]
		internal 七丗丛丁丗与三不万 CurrencyToXP; //Field offset: 0x1F0
		[JsonProperty("lp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丐丂丌丏丈丟丈丄业> LockParams; //Field offset: 0x230
		[JsonProperty("en", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool Endless; //Field offset: 0x238
		[JsonProperty("in", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<String> IgnoredNotifications; //Field offset: 0x240
		[JsonProperty("spt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 世万三丙不三世丂三 SpinType; //Field offset: 0x248
		[JsonProperty(PropertyName = "bgs", ItemConverterType = typeof(七丐丞丒业一一三世), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<七丗丛丁丗与三不万> GoldenSquareReward; //Field offset: 0x250
		[JsonProperty(PropertyName = "bgsa", ItemConverterType = typeof(七丐丞丒业一一三世), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<七丗丛丁丗与三不万> GoldenSquareRewardAlternative; //Field offset: 0x258
		[JsonProperty("bwon", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<Decimal> BingoOnBoardWeight; //Field offset: 0x260
		[JsonProperty("bwoff", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<Decimal> BingoOffBoardWeight; //Field offset: 0x268
		[JsonProperty("bwmin", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal decimal BingoMinWeight; //Field offset: 0x270
		[JsonProperty("trm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 三下丛一丌一东专一 TailRepeatMode; //Field offset: 0x280
		[JsonProperty("tol", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 TailOpenLimit; //Field offset: 0x284
		[JsonProperty("tcc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 TailCompletionCellId; //Field offset: 0x28C
		[JsonProperty("trpm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 万丛世且丄丗丗东丆 TailRepeatPriceMultiplier; //Field offset: 0x294
		[JsonProperty("wpt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 世丛丒丗且丝丝一丁 WheelPriceType; //Field offset: 0x2A8
		[JsonProperty("wsc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 WheelSpinCount; //Field offset: 0x2AC
		[JsonProperty("wbn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 WheelBattlesPerSpin; //Field offset: 0x2B4
		[JsonProperty("wbb", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool WheelBattlesBeforeCount; //Field offset: 0x2BC
		[JsonProperty("wip", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string WheelInAppProduct; //Field offset: 0x2C0
		[JsonProperty("wnx", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 WheelNext; //Field offset: 0x2C8
		[JsonProperty("wvs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丟丁不丆一丙丏世业 WheelVisual; //Field offset: 0x2D0
		[JsonProperty("wdk", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string WheelDescriptionKey; //Field offset: 0x2D8

		public 丕丆上专业丑丄丑下() { }

		public bool 丁丝东且且上丟万不() { }

	}

	public class 丘万丒丛丞万丌不丘
	{
		[JsonProperty("i")]
		internal 丅丂丈丄丆丟专丟万 Id; //Field offset: 0x10
		[JsonProperty("d")]
		internal string Description; //Field offset: 0x18
		[JsonProperty("as")]
		internal GameTaskActionSettings ActionSettings; //Field offset: 0x20
		[JsonProperty("rt")]
		internal 丆世丌丕丟三业丑丛 RewardAlgorithmType; //Field offset: 0x28
		[JsonProperty("xp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅丂丈丄丆丟专丟万> XPTaskComplete; //Field offset: 0x30
		[JsonProperty("pr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅丂丈丄丆丟专丟万> ProxyTaskComplete; //Field offset: 0x38

		public 丘万丒丛丞万丌不丘() { }

	}

	public sealed class 丙丝丝丙丑丘业丂丟
	{
		[JsonProperty("wl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string WeaponLevel; //Field offset: 0x10
		[JsonProperty("wr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string WeaponRarity; //Field offset: 0x18
		[JsonProperty("ms", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string ModuleSlots; //Field offset: 0x20
		[JsonProperty("mr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string ModuleRarity; //Field offset: 0x28
		[JsonProperty("mul", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string ModuleUpLevel; //Field offset: 0x30
		[JsonProperty("mt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string ModuleTypes; //Field offset: 0x38

		public 丙丝丝丙丑丘业丂丟() { }

	}

	public sealed class 业丝丂丄专丝丞丘丝
	{
		[JsonProperty("i")]
		internal 丅丂丈丄丆丟专丟万 Index; //Field offset: 0x10
		[JsonProperty("ti", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 TaskId; //Field offset: 0x18
		[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 NeededCount; //Field offset: 0x20
		[JsonConverter(typeof(七丐丞丒业一一三世))]
		[JsonProperty("tp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 七丗丛丁丗与三不万 TaskPrice; //Field offset: 0x28
		[JsonProperty(PropertyName = "r", ItemConverterType = typeof(七丐丞丒业一一三世), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<七丗丛丁丗与三不万> Rewards; //Field offset: 0x68
		[JsonProperty("g", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 Group; //Field offset: 0x70
		[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 Priority; //Field offset: 0x78
		[JsonConverter(typeof(丄丆丏上且丟业与丅))]
		[JsonProperty("cd")]
		internal 丅丂丈丄丆丟专丟万 CoolDown; //Field offset: 0x80
		[JsonProperty("cs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal GameConditionSettings ConditionSettings; //Field offset: 0x88
		[JsonProperty("ip", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IsPremium; //Field offset: 0x90

		public 业丝丂丄专丝丞丘丝() { }

	}

	public sealed class 东丌丆丑丕七丕与下
	{
		[JsonProperty("s")]
		internal 丌丛丒业下一丐东丂 Settings; //Field offset: 0x10
		[JsonProperty("wt")]
		internal List<丏丏丞一且丛丏丟丘> WeaponTypes; //Field offset: 0x18
		[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<下丗丏三丆世且东万> Pools; //Field offset: 0x20
		[JsonProperty("ls", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丙丝丝丙丑丘业丂丟 Loadout; //Field offset: 0x28

		public 东丌丆丑丕七丕与下() { }

	}

	[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丂丂丈丅丑丆不丁丟> Schedule; //Field offset: 0x10
	[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<上丟丄丂丄一丁丌丘> Events; //Field offset: 0x18
	[JsonProperty("m", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丘万丒丛丞万丌不丘> Mechanics; //Field offset: 0x20
	[JsonProperty("tb", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丗丙丏丗三专丞丈丞> TasksBase; //Field offset: 0x28

	public 三丒东上丌丈丝丝丆() { }

}
