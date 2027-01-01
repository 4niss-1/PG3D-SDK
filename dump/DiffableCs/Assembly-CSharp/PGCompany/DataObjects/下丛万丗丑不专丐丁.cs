namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::TemplateEvents (180), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
[世丞下丛不且专三丕(ConfigId::TemplateEventsForB (219), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 下丛万丗丑不专丐丁
{
	internal sealed class 丂不丁世七丁上丂与
	{
		internal readonly List<丅万丟丂丆丙且一丂> 七丄丐丏且丞丒丈丛; //Field offset: 0x10
		internal readonly List<string> 丄专七世丆且万丆丐; //Field offset: 0x18

		public 丂不丁世七丁上丂与() { }

		internal static 丂不丁世七丁上丂与 丘丙丒丄丏东丟丆丝(string 且七丕丏丒丅丝七丑) { }

	}

	internal sealed class 丅万东专且专丅丛丗
	{
		[JsonProperty("tc")]
		internal string RunTicketCurrency; //Field offset: 0x10
		[JsonConverter(typeof(丝不上上丌七下七世))]
		[JsonProperty("rd")]
		internal 丝且世丝丐业丏丂丟 RunDuration; //Field offset: 0x18
		[JsonProperty("wls")]
		internal 丝且世丝丐业丏丂丟 WinLadderSize; //Field offset: 0x20
		[JsonProperty("lls")]
		internal 丝且世丝丐业丏丂丟 LossLadderSize; //Field offset: 0x28
		[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
		[JsonProperty("wrr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅万丟丂丆丙且一丂 WinRunReward; //Field offset: 0x30
		[JsonProperty("fert", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string FreeEntryResetTime; //Field offset: 0x70
		[JsonProperty("gee", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool GemEntryEnabled; //Field offset: 0x78
		[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
		[JsonProperty("gep", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅万丟丂丆丙且一丂 GemEntryPrice; //Field offset: 0x80
		[JsonProperty("gem", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丏三一丌丞下丝丘且 GemEntryMultiplier; //Field offset: 0xC0
		[JsonProperty("gel", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 GemEntryLimit; //Field offset: 0xD4
		[JsonProperty("sw")]
		internal 丝且世丝丐业丏丂丟 SuccessWins; //Field offset: 0xDC
		[JsonProperty("oer", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 OfferEveryRuns; //Field offset: 0xE4
		[JsonProperty("odl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 OfferDailyLimit; //Field offset: 0xEC
		[JsonConverter(typeof(丝不上上丌七下七世))]
		[JsonProperty("od", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 OfferDuration; //Field offset: 0xF4
		[JsonConverter(typeof(丝不上上丌七下七世))]
		[JsonProperty("omut", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 OfferMinUseTime; //Field offset: 0xFC
		[JsonConverter(typeof(丝不上上丌七下七世))]
		[JsonProperty("pt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 PlayoutTime; //Field offset: 0x104
		[JsonConverter(typeof(丝不上上丌七下七世))]
		[JsonProperty("ct")]
		internal 丝且世丝丐业丏丂丟 ClaimTime; //Field offset: 0x10C

		public 丅万东专且专丅丛丗() { }

	}

	internal class 丅上丙丂世丌丈丝七
	{
		[JsonProperty("rcp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丘且丘丝万丆丑丁三 Recipe; //Field offset: 0x10
		[JsonProperty("wb", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丌与丑下下丅丆东丈 WeightBanks; //Field offset: 0x18
		[JsonProperty("i")]
		internal 丝且世丝丐业丏丂丟 EventId; //Field offset: 0x20
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝业丆丆下上丒丑东 Type; //Field offset: 0x28
		[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Style; //Field offset: 0x30
		[JsonProperty("l", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 LevelOpen; //Field offset: 0x38
		[JsonProperty("bl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 BannerLevelOpen; //Field offset: 0x40
		[JsonProperty("m", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丝且世丝丐业丏丂丟> MechanicIds; //Field offset: 0x48
		[JsonConverter(typeof(丝不上上丌七下七世))]
		[JsonProperty("isd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 InfoStageDuration; //Field offset: 0x50
		[JsonConverter(typeof(丝不上上丌七下七世))]
		[JsonProperty("acsd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 ActiveStageDuration; //Field offset: 0x58
		[JsonConverter(typeof(丝不上上丌七下七世))]
		[JsonProperty("adsd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 AddedStageDuration; //Field offset: 0x60
		[JsonConverter(typeof(丝不上上丌七下七世))]
		[JsonProperty("tp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 TimeUntilEndActiveStageForPopUp; //Field offset: 0x68
		[JsonProperty("mpn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string MainPrefabName; //Field offset: 0x70
		[JsonProperty("npn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string NotificationPrefabName; //Field offset: 0x78
		[JsonProperty("ipn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string InfoPrefabName; //Field offset: 0x80
		[JsonProperty("lbpn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string LobbyButtonPrefabName; //Field offset: 0x88
		[JsonProperty("lvpn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string LobbyViewPrefabName; //Field offset: 0x90
		[JsonProperty("lvpn1", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string LobbyViewAdditional1PrefabName; //Field offset: 0x98
		[JsonProperty("lvpn2", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string LobbyViewAdditional2PrefabName; //Field offset: 0xA0
		[JsonProperty("rtm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 ReRollTasksCount; //Field offset: 0xA8
		[JsonProperty("p")]
		internal List<且业丁丅专丛七一丙> Progresses; //Field offset: 0xB0
		[JsonProperty("ta", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丑业丆上丅丑上世丄> TaskAlgorithmSettings; //Field offset: 0xB8
		[JsonProperty("ms", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丟丞万丈丒丈丞丌丞> MechanicsSchedule; //Field offset: 0xC0
		[JsonProperty("nbe", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<七世丈世与丙下丟业> NotificationBannerEnabled; //Field offset: 0xC8
		[JsonProperty("tfs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool HasTransitionFormStore; //Field offset: 0xD0
		[JsonProperty("tu", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string TimeUpdate; //Field offset: 0xD8
		[JsonConverter(typeof(丝不上上丌七下七世))]
		[JsonProperty("ttco", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 TimeToCheckOutEvent; //Field offset: 0xE0
		[JsonProperty("ckc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int СongratulationKeysCount; //Field offset: 0xE8
		[JsonProperty("cmes", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丁丏东与丐且且丝万> CanMoveToEventStages; //Field offset: 0xF0
		[JsonProperty("slbs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丁丏东与丐且且丝万> ShowLobbyButtonStages; //Field offset: 0xF8
		[JsonProperty("slvs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丁丏东与丐且且丝万> ShowLobbyViewStages; //Field offset: 0x100
		[JsonProperty("ecs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丁丏东与丐且且丝万> EnableCashbackStages; //Field offset: 0x108
		[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
		[JsonProperty("ppop", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅万丟丂丆丙且一丂 PremiumPackOnePrice; //Field offset: 0x110
		[JsonProperty(PropertyName = "ppob", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅万丟丂丆丙且一丂> PremiumPackOneBonus; //Field offset: 0x150
		[JsonProperty("ppos", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int PremiumPackOneSale; //Field offset: 0x158
		[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
		[JsonProperty("pptp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅万丟丂丆丙且一丂 PremiumPackTwoPrice; //Field offset: 0x160
		[JsonProperty(PropertyName = "pptb", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅万丟丂丆丙且一丂> PremiumPackTwoBonus; //Field offset: 0x1A0
		[JsonProperty("ppts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int PremiumPackTwoSale; //Field offset: 0x1A8
		[JsonProperty("ppv", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丂不丏一七丐丝与丝 PremiumPassView; //Field offset: 0x1AC
		[JsonProperty(PropertyName = "ppr", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅万丟丂丆丙且一丂> PremiumPassRewards; //Field offset: 0x1B0
		[JsonProperty(PropertyName = "ppbr", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅万丟丂丆丙且一丂> PremiumPassBasicBuyRewards; //Field offset: 0x1B8
		[JsonProperty(PropertyName = "ppar", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅万丟丂丆丙且一丂> PremiumPassAdvancedBuyRewards; //Field offset: 0x1C0
		[JsonProperty("plml", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int PremiumLimitMultiplier; //Field offset: 0x1C8
		[JsonProperty("prml", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int PremiumRewardMultiplier; //Field offset: 0x1CC
		[JsonConverter(typeof(丝不上上丌七下七世))]
		[JsonProperty("bnst", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 OfferNotificationStart; //Field offset: 0x1D0
		[JsonConverter(typeof(丝不上上丌七下七世))]
		[JsonProperty("bnet", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 OfferNotificationEnd; //Field offset: 0x1D8
		[JsonProperty("onpi", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 OfferNotificationProgressId; //Field offset: 0x1E0
		[JsonProperty("onpcc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 OfferNotificationPurchasedCellsCount; //Field offset: 0x1E8
		[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
		[JsonProperty("bpop", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅万丟丂丆丙且一丂 BoosterPackOnePrice; //Field offset: 0x1F0
		[JsonProperty(PropertyName = "bpob", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅万丟丂丆丙且一丂> BoosterPackOneBonus; //Field offset: 0x230
		[JsonProperty("bpos", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int BoosterPackOneSale; //Field offset: 0x238
		[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
		[JsonProperty("bptp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅万丟丂丆丙且一丂 BoosterPackTwoPrice; //Field offset: 0x240
		[JsonProperty(PropertyName = "bptb", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅万丟丂丆丙且一丂> BoosterPackTwoBonus; //Field offset: 0x280
		[JsonProperty("bpts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int BoosterPackTwoSale; //Field offset: 0x288
		[JsonProperty("bml", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int BoosterMultiplier; //Field offset: 0x28C
		[JsonProperty("agra")]
		internal bool AutoGiveRewardInAddedStage; //Field offset: 0x290
		[JsonProperty(PropertyName = "mr", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅万丟丂丆丙且一丂> MainRewards; //Field offset: 0x298
		[JsonProperty("sp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool ShowMainRewardsInPreview; //Field offset: 0x2A0
		[JsonProperty("sis", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<且丏丆上丄丅丘丙世> ShopItems; //Field offset: 0x2A8
		[JsonProperty(PropertyName = "ippr", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅万丟丂丆丙且一丂> InfoPopupPreviewRewards; //Field offset: 0x2B0
		[JsonProperty("ppd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string PreviewPopupData; //Field offset: 0x2B8
		[JsonProperty("ppg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string PreviewPopupGift; //Field offset: 0x2C0
		[JsonProperty("lmaaec", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool LeaveMechanicsActiveAfterEventCompletion; //Field offset: 0x2C8
		[JsonProperty("lmp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool DisableMechanicsByProgress; //Field offset: 0x2C9
		[JsonProperty("cpdm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 CompletedProgressToDisableMechanics; //Field offset: 0x2CC
		[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
		[JsonProperty("btc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅万丟丂丆丙且一丂 TicketCurrency; //Field offset: 0x2D8
		[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
		[JsonProperty("bsc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅万丟丂丆丙且一丂 SelectorCurrency; //Field offset: 0x318
		[JsonProperty("bcc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 CounterCurrency; //Field offset: 0x358
		[JsonProperty("bshc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 ShopCurrency; //Field offset: 0x360
		[JsonProperty("lec", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 LinkedEventCurrency; //Field offset: 0x368
		[JsonProperty("lei", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 LinkedEventId; //Field offset: 0x370
		[JsonProperty("csrc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<三丛丘丘丕丌丛丞且> CurrencySources; //Field offset: 0x378
		[JsonProperty("cmod", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<string> ColumnModules; //Field offset: 0x380
		[JsonProperty("hudc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<string> HudCurrencies; //Field offset: 0x388
		[JsonProperty("abtn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string ActionButton; //Field offset: 0x390
		[JsonProperty("abc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string ActionButtonCurrency; //Field offset: 0x398
		[JsonProperty("bhk", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string BottomHintKey; //Field offset: 0x3A0
		[JsonProperty("bhkm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string BottomHintKeyMainClaimed; //Field offset: 0x3A8
		[JsonProperty("bhka", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string BottomHintKeyAllClaimed; //Field offset: 0x3B0
		[JsonProperty("run", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 下丘丐丏丐万丏丝丕 Run; //Field offset: 0x3B8
		[JsonProperty("its", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IsTiedToSchedule; //Field offset: 0x3C0
		[JsonProperty("exs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 且专丙丛丞丑丈丁丅 ExpSource; //Field offset: 0x3C4
		[JsonProperty("lxa", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 LapExpAmount; //Field offset: 0x3C8
		[JsonConverter(typeof(丝不上上丌七下七世))]
		[JsonProperty("wrp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 WheelRefreshPeriod; //Field offset: 0x3D0
		[JsonProperty("wfw", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 WheelFirst; //Field offset: 0x3D8

		public 丅上丙丂世丌丈丝七() { }

		private static bool 丌丈丌丌东丂丆丒丒(List<丅万丟丂丆丙且一丂> 丗丄与丛丙丏丂不丆) { }

		internal 丂不丏一七丐丝与丝 世东七丏业一丏丄丘() { }

	}

	internal sealed class 丅丗丌丆东丘丏丐丂
	{
		[JsonProperty("c")]
		internal string CurrencyId; //Field offset: 0x10
		[JsonProperty("s")]
		internal decimal StartWeight; //Field offset: 0x18
		[JsonProperty("st")]
		internal decimal Step; //Field offset: 0x28
		[JsonProperty("m")]
		internal Nullable<decimal> MinWeight; //Field offset: 0x38

		public 丅丗丌丆东丘丏丐丂() { }

	}

	internal class 万世专下业丐丆不东
	{
		[JsonProperty("i")]
		internal 丝且世丝丐业丏丂丟 Id; //Field offset: 0x10
		[JsonProperty("tx", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Texture; //Field offset: 0x18
		[JsonProperty("d", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Description; //Field offset: 0x20
		[JsonProperty("sp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool ShowProgress; //Field offset: 0x28
		[JsonProperty("as", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal GameTaskActionSettings ActionSettings; //Field offset: 0x30
		[JsonProperty("ts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 万七万与不丟上与丟 TransitionSettings; //Field offset: 0x38

		public 万世专下业丐丆不东() { }

	}

	internal sealed class 三丛丘丘丕丌丛丞且
	{
		[JsonProperty("ei")]
		internal 丝且世丝丐业丏丂丟 EventId; //Field offset: 0x10
		[JsonProperty("ci")]
		internal 丝且世丝丐业丏丂丟 CurrencyId; //Field offset: 0x18

		public 三丛丘丘丕丌丛丞且() { }

	}

	internal sealed class 下丘丐丏丐万丏丝丕
	{
		[JsonProperty("s")]
		internal 丅万东专且专丅丛丗 Settings; //Field offset: 0x10
		[JsonProperty("wt")]
		internal List<且东上丆丘一不丘专> WeaponTypes; //Field offset: 0x18
		[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丐丏丁丞丄一不丛丏> Pools; //Field offset: 0x20
		[JsonProperty("ls", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 与丙丑七下丕丑丒丗 Loadout; //Field offset: 0x28

		public 下丘丐丏丐万丏丝丕() { }

	}

	internal sealed class 丌与丑下下丅丆东丈
	{
		[JsonProperty("r", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅丗丌丆东丘丏丐丂> Recipe; //Field offset: 0x10
		[JsonProperty("b", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅丗丌丆东丘丏丐丂> Battle; //Field offset: 0x18

		public 丌与丑下下丅丆东丈() { }

	}

	internal sealed class 与丙丑七下丕丑丒丗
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

		public 与丙丑七下丕丑丒丗() { }

	}

	internal class 丏丑丘且丄丒丞丏丑
	{
		[JsonProperty("rp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool RecipePrice; //Field offset: 0x10
		[JsonProperty("i")]
		internal 丝且世丝丐业丏丂丟 Id; //Field offset: 0x14
		[JsonConverter(typeof(丘丞万且丆丌丘且丟), new IL2CPP_TYPE_OBJECT[] {True})]
		[JsonProperty("r")]
		internal 丅万丟丂丆丙且一丂 Reward; //Field offset: 0x20
		[JsonConverter(typeof(丘丞万且丆丌丘且丟), new IL2CPP_TYPE_OBJECT[] {True})]
		[JsonProperty("ar")]
		internal 丅万丟丂丆丙且一丂 AlternateReward; //Field offset: 0x60
		[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
		[JsonProperty("adr")]
		internal 丅万丟丂丆丙且一丂 AdditionalReward; //Field offset: 0xA0
		[JsonProperty("xa", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 XPAmount; //Field offset: 0xE0
		[JsonConverter(typeof(丘丞万且丆丌丘且丟), new IL2CPP_TYPE_OBJECT[] {True})]
		[JsonProperty("pr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅万丟丂丆丙且一丂 Price; //Field offset: 0xE8
		[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 Size; //Field offset: 0x128
		[JsonProperty("bl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 BuyLimit; //Field offset: 0x130
		[JsonProperty("dc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丏三一丌丞下丝丘且 DropChance; //Field offset: 0x138
		[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool Cool; //Field offset: 0x14C
		[JsonProperty("sp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool ShowInPreview; //Field offset: 0x14D
		[JsonProperty("ip", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IsPremium; //Field offset: 0x14E
		[JsonProperty("ci", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丝且世丝丐业丏丂丟> CellIds; //Field offset: 0x150
		[JsonProperty("coi", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 ColumnIndex; //Field offset: 0x158
		[JsonProperty("hr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool HideReward; //Field offset: 0x160
		[JsonProperty("ap", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool AutoPurchase; //Field offset: 0x161
		[JsonProperty("sl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool ShowLabel; //Field offset: 0x162
		[JsonProperty("it", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IsTail; //Field offset: 0x163

		public 丏丑丘且丄丒丞丏丑() { }

	}

	internal class 丐一七丏七丆丆丕七
	{
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x10
		[JsonProperty("i")]
		internal 丝且世丝丐业丏丂丟 EventId; //Field offset: 0x14
		[JsonProperty("sd")]
		internal DateTime StartDate; //Field offset: 0x20

		public 丐一七丏七丆丆丕七() { }

	}

	internal sealed class 丐丏丁丞丄一不丛丏
	{
		[JsonProperty("n")]
		internal string PoolSheet; //Field offset: 0x10
		[JsonProperty("w")]
		internal List<丝业世业丈且丈东丘> Weapons; //Field offset: 0x18

		public 丐丏丁丞丄一不丛丏() { }

	}

	internal sealed class 丑丙丏丐与三一丂上
	{
		internal readonly List<string> 丄专七世丆且万丆丐; //Field offset: 0x10
		internal 丒丟丁丒丁不丕丙丞 业三丕万东丂丅丑丌; //Field offset: 0x18
		internal int 且上丆丙丘一丄不丘; //Field offset: 0x1C

		public 丑丙丏丐与三一丂上() { }

		private void 丆丑丆东丁下万丌丁(string 且七丕丏丒丅丝七丑) { }

		private void 不丐业丁丌丄丛三一(string 且七丕丏丒丅丝七丑) { }

		internal static 丑丙丏丐与三一丂上 丘丙丒丄丏东丟丆丝(string 且七丕丏丒丅丝七丑) { }

	}

	internal sealed class 丑业丆上丅丑上世丄
	{
		[JsonProperty("i")]
		internal 丝且世丝丐业丏丂丟 Id; //Field offset: 0x10
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 不业丌丌丕丟世丂不 AlgorithmType; //Field offset: 0x18
		[JsonProperty("ts", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<业七丝丁丅专丝七三> TaskSettings; //Field offset: 0x20

		public 丑业丆上丅丑上世丄() { }

	}

	internal class 专业丛丝三丁不丐丝
	{
		[JsonProperty("rb", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string RewardBank; //Field offset: 0x10
		[JsonProperty("i")]
		internal 丝且世丝丐业丏丂丟 Id; //Field offset: 0x18
		[JsonProperty("d")]
		internal string Description; //Field offset: 0x20
		[JsonProperty("as")]
		internal GameTaskActionSettings ActionSettings; //Field offset: 0x28
		[JsonProperty("rt")]
		internal 丘丘万丄丒东丅丒三 RewardAlgorithmType; //Field offset: 0x30
		[JsonProperty("xp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丝且世丝丐业丏丂丟> XPTaskComplete; //Field offset: 0x38
		[JsonProperty("pr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丝且世丝丐业丏丂丟> ProxyTaskComplete; //Field offset: 0x40

		public 专业丛丝三丁不丐丝() { }

	}

	internal sealed class 且丏丆上丄丅丘丙世
	{
		[JsonProperty("i")]
		internal string Name; //Field offset: 0x10
		[JsonProperty("oi", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丝且世丝丐业丏丂丟> OfferIds; //Field offset: 0x18
		[JsonProperty("ubp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int UnlockByProgress; //Field offset: 0x20

		public 且丏丆上丄丅丘丙世() { }

	}

	internal class 且业丁丅专丛七一丙
	{
		[JsonProperty("rm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丗三丆万一丟丆丄丈 RepeatMode; //Field offset: 0x10
		[JsonProperty("i")]
		internal 丝且世丝丐业丏丂丟 Id; //Field offset: 0x14
		[JsonProperty("t")]
		internal 丟丗丄丌丌丘丏丌业 Type; //Field offset: 0x1C
		[JsonProperty("so", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 StartOffset; //Field offset: 0x20
		[JsonProperty("iso", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IgnoreStartOffsetByPremium; //Field offset: 0x28
		[JsonProperty("cu", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal decimal CashBackFromUSD; //Field offset: 0x30
		[JsonProperty("cg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal decimal CashBackFromGems; //Field offset: 0x40
		[JsonProperty("cc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal decimal CashBackFromCoins; //Field offset: 0x50
		[JsonProperty("cpp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal decimal CashBackFromPixelPassCurrency; //Field offset: 0x60
		[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
		[JsonProperty("ixp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅万丟丂丆丙且一丂 ItemForXP; //Field offset: 0x70
		[JsonProperty("apn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string AdsPointName; //Field offset: 0xB0
		[JsonProperty("apna", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string AdsPointNameForAnalytic; //Field offset: 0xB8
		[JsonProperty("apnc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string AdsPointNameForCell; //Field offset: 0xC0
		[JsonProperty("pm1", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丏三一丌丞下丝丘且 PriceMultiplier1; //Field offset: 0xC8
		[JsonProperty("pm2", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丏三一丌丞下丝丘且 PriceMultiplier2; //Field offset: 0xDC
		[JsonProperty("scs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool ShowCurrencyInStore; //Field offset: 0xF0
		[JsonConverter(typeof(丘丞万且丆丌丘且丟), new IL2CPP_TYPE_OBJECT[] {True})]
		[JsonProperty("ocp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅万丟丂丆丙且一丂 OpenCellPrice; //Field offset: 0xF8
		[JsonConverter(typeof(丘丞万且丆丌丘且丟), new IL2CPP_TYPE_OBJECT[] {True})]
		[JsonProperty("gp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅万丟丂丆丙且一丂 GemsOpenCellPrice; //Field offset: 0x138
		[JsonProperty("tgm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 三丌业丏专七丘三丕 ToGameMode; //Field offset: 0x178
		[JsonProperty("c")]
		internal List<丏丑丘且丄丒丞丏丑> Cells; //Field offset: 0x180
		[JsonProperty(PropertyName = "mr", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅万丟丂丆丙且一丂> MainRewards; //Field offset: 0x188
		[JsonProperty(PropertyName = "mra", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅万丟丂丆丙且一丂> MainRewardsAlternative; //Field offset: 0x190
		[JsonProperty("sp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool ShowMainRewardsInPreview; //Field offset: 0x198
		[JsonProperty("mrbu", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IsMainRewardBuyUnlimited; //Field offset: 0x199
		[JsonProperty(PropertyName = "isp", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅万丟丂丆丙且一丂> ItemsShowInPreview; //Field offset: 0x1A0
		[JsonProperty("hwp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 下上一丟三丙不丄丏 HowItWorkPlace; //Field offset: 0x1A8
		[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
		[JsonProperty("ie", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅万丟丂丆丙且一丂 ItemExp; //Field offset: 0x1B0
		[JsonProperty("bo", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool Boost; //Field offset: 0x1F0
		[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
		[JsonProperty("ctx")]
		internal 丅万丟丂丆丙且一丂 CurrencyToXP; //Field offset: 0x1F8
		[JsonProperty("lp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<东丘丂丆丂业丌丈丟> LockParams; //Field offset: 0x238
		[JsonProperty("en", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool Endless; //Field offset: 0x240
		[JsonProperty("in", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<string> IgnoredNotifications; //Field offset: 0x248
		[JsonProperty("spt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丌丈丏七丏丛丕丑丂 SpinType; //Field offset: 0x250
		[JsonProperty(PropertyName = "bgs", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅万丟丂丆丙且一丂> GoldenSquareReward; //Field offset: 0x258
		[JsonProperty(PropertyName = "bgsa", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅万丟丂丆丙且一丂> GoldenSquareRewardAlternative; //Field offset: 0x260
		[JsonProperty("bwon", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<decimal> BingoOnBoardWeight; //Field offset: 0x268
		[JsonProperty("bwoff", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<decimal> BingoOffBoardWeight; //Field offset: 0x270
		[JsonProperty("bwmin", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal decimal BingoMinWeight; //Field offset: 0x278
		[JsonProperty("trm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丗三丆万一丟丆丄丈 TailRepeatMode; //Field offset: 0x288
		[JsonProperty("tol", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 TailOpenLimit; //Field offset: 0x28C
		[JsonProperty("tcc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 TailCompletionCellId; //Field offset: 0x294
		[JsonProperty("trpm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丏三一丌丞下丝丘且 TailRepeatPriceMultiplier; //Field offset: 0x29C
		[JsonProperty("wpt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丐丛丄丂丘七丗丑丙 WheelPriceType; //Field offset: 0x2B0
		[JsonProperty("wsc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 WheelSpinCount; //Field offset: 0x2B4
		[JsonProperty("wbn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 WheelBattlesPerSpin; //Field offset: 0x2BC
		[JsonProperty("wbb", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool WheelBattlesBeforeCount; //Field offset: 0x2C4
		[JsonProperty("wip", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string WheelInAppProduct; //Field offset: 0x2C8
		[JsonProperty("wnx", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 WheelNext; //Field offset: 0x2D0
		[JsonProperty("wvs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 万丌专丆上丌上专丒 WheelVisual; //Field offset: 0x2D8
		[JsonProperty("wdk", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string WheelDescriptionKey; //Field offset: 0x2E0

		public 且业丁丅专丛七一丙() { }

		public bool 七丐丏七与专丅丏丟() { }

	}

	internal sealed class 且东上丆丘一不丘专
	{
		[JsonProperty("o")]
		internal 丝且世丝丐业丏丂丟 Order; //Field offset: 0x10
		[JsonProperty("t")]
		internal string WeaponType; //Field offset: 0x18
		[JsonProperty("sc")]
		internal 丝且世丝丐业丏丂丟 ShowCount; //Field offset: 0x20
		[JsonProperty("ps")]
		internal string PoolSheet; //Field offset: 0x28

		public 且东上丆丘一不丘专() { }

	}

	internal sealed class 丘且丘丝万丆丑丁三
	{
		[JsonProperty("t")]
		internal 丝且世丝丐业丏丂丟 RecipeTotal; //Field offset: 0x10
		[JsonProperty("k")]
		internal 丝且世丝丐业丏丂丟 RecipeKinds; //Field offset: 0x18

		public 丘且丘丝万丆丑丁三() { }

	}

	internal sealed class 业七丝丁丅专丝七三
	{
		[JsonProperty("i")]
		internal 丝且世丝丐业丏丂丟 Index; //Field offset: 0x10
		[JsonProperty("ti", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 TaskId; //Field offset: 0x18
		[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 NeededCount; //Field offset: 0x20
		[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
		[JsonProperty("tp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅万丟丂丆丙且一丂 TaskPrice; //Field offset: 0x28
		[JsonProperty(PropertyName = "r", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅万丟丂丆丙且一丂> Rewards; //Field offset: 0x68
		[JsonProperty("g", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 Group; //Field offset: 0x70
		[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 Priority; //Field offset: 0x78
		[JsonConverter(typeof(丝不上上丌七下七世))]
		[JsonProperty("cd")]
		internal 丝且世丝丐业丏丂丟 CoolDown; //Field offset: 0x80
		[JsonProperty("cs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal GameConditionSettings ConditionSettings; //Field offset: 0x88
		[JsonProperty("ip", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool IsPremium; //Field offset: 0x90

		public 业七丝丁丅专丝七三() { }

	}

	internal class 东丘丂丆丂业丌丈丟
	{
		[JsonProperty("lt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丆丞丑丗下丂丙丕与 LockType; //Field offset: 0x10
		[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 IntParam; //Field offset: 0x14

		public 东丘丂丆丂业丌丈丟() { }

	}

	internal sealed class 丝业世业丈且丈东丘
	{
		[JsonProperty("i")]
		internal 丝且世丝丐业丏丂丟 Id; //Field offset: 0x10
		[JsonProperty("w")]
		internal 丝且世丝丐业丏丂丟 Weapon; //Field offset: 0x18
		[JsonProperty("sw", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丏三一丌丞下丝丘且 StartWeight; //Field offset: 0x20
		[JsonProperty("g", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丏三一丌丞下丝丘且 Growth; //Field offset: 0x34
		[JsonProperty("op", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string OfferPrice; //Field offset: 0x48

		public 丝业世业丈且丈东丘() { }

	}

	internal sealed class 丟丞万丈丒丈丞丌丞
	{
		[JsonProperty("i")]
		internal 丝且世丝丐业丏丂丟 Id; //Field offset: 0x10
		[JsonProperty("sd")]
		internal DateTime StartDate; //Field offset: 0x18
		[JsonProperty("ed")]
		internal DateTime EndDate; //Field offset: 0x20

		public 丟丞万丈丒丈丞丌丞() { }

	}

	internal const string 丂丛丗世丏丁丆不一; //Field offset: 0x0
	[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丐一七丏七丆丆丕七> Schedule; //Field offset: 0x10
	[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丅上丙丂世丌丈丝七> Events; //Field offset: 0x18
	[JsonProperty("m", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<专业丛丝三丁不丐丝> Mechanics; //Field offset: 0x20
	[JsonProperty("tb", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<万世专下业丐丆不东> TasksBase; //Field offset: 0x28

	public 下丛万丗丑不专丐丁() { }

}
