//Type is in global namespace

internal sealed class DeveloperConsoleView : MonoBehaviour
{
	internal static DeveloperConsoleView 三丄丌丛丏丅与丗丏; //Field offset: 0x0
	public UILabel graphicsDeviceType; //Field offset: 0x20
	public UIInput socialIdInput; //Field offset: 0x28
	[SerializeField]
	private UILabel _batteryLevelNotificationThresholdLabel; //Field offset: 0x30
	[SerializeField]
	private UISlider _batteryLevelNotificationThresholdSlider; //Field offset: 0x38
	public UIToggle adIdCheckbox; //Field offset: 0x40
	public UIInput appVersionInput; //Field offset: 0x48
	public UIToggle areLogsEnabledCheckbox; //Field offset: 0x50
	public UILabel balanceFlagSyncedMarch2018Label; //Field offset: 0x58
	public UIInput cohortsInput; //Field offset: 0x60
	public UIInput coinsInput; //Field offset: 0x68
	public UIInput daysInput; //Field offset: 0x70
	public UILabel deviceInfo; //Field offset: 0x78
	public UIInput devicePushTokenInput; //Field offset: 0x80
	public UILabel diagonalInfo; //Field offset: 0x88
	public UILabel shadowBanResult; //Field offset: 0x90
	public UIToggle downgradeResolutionCheckbox; //Field offset: 0x98
	public UIInput enemiesInCampaignInput; //Field offset: 0xA0
	public UIInput enemyCountInSurvivalWave; //Field offset: 0xA8
	public UILabel experienceLabel; //Field offset: 0xB0
	public UISlider experienceSlider; //Field offset: 0xB8
	public UILabel clanExperienceLabel; //Field offset: 0xC0
	public UISlider clanExperienceSlider; //Field offset: 0xC8
	public UIToggle fbRewardCheckbox; //Field offset: 0xD0
	public UIToggle gameGUIOffMode; //Field offset: 0xD8
	public UIToggle clanTimeRestrictionsToggle; //Field offset: 0xE0
	public UIToggle showUpdateBannerToggle; //Field offset: 0xE8
	public UIInput gemsInput; //Field offset: 0xF0
	public UIToggle isBalanceMarch2018; //Field offset: 0xF8
	public UIToggle isFpsVisibleCheckbox; //Field offset: 0x100
	public UIToggle isDebugGuiVisibleCheckbox; //Field offset: 0x108
	public UIToggle isEditorCloudCheckbox; //Field offset: 0x110
	public UIToggle isEventX3ForcedCheckbox; //Field offset: 0x118
	public UIToggle isNoDetectCheckbox; //Field offset: 0x120
	public UIToggle isolatedProtocol; //Field offset: 0x128
	public UIToggle localPhoton; //Field offset: 0x130
	public UIInput localPhotonInput; //Field offset: 0x138
	public UIToggle testPhoton; //Field offset: 0x140
	public UIInput isolatedProtocolInput; //Field offset: 0x148
	public UIToggle isPayingCheckbox; //Field offset: 0x150
	public UIToggle isPixelGunLowCheckbox; //Field offset: 0x158
	public UIToggle fakeMultiplayerCheckbox; //Field offset: 0x160
	public UIToggle devPlaytest; //Field offset: 0x168
	public UIInput devPlaytestTimeInput; //Field offset: 0x170
	public UILabel leagueLabel; //Field offset: 0x178
	public UISlider leagueSlider; //Field offset: 0x180
	public UILabel levelLabel; //Field offset: 0x188
	public UISlider levelSlider; //Field offset: 0x190
	public UILabel sumExpLabel; //Field offset: 0x198
	public UILabel clanLevelLabel; //Field offset: 0x1A0
	public UISlider clanLevelSlider; //Field offset: 0x1A8
	public UIButton markCloudAsBadButton; //Field offset: 0x1B0
	public UIToggle memoryCheckbox; //Field offset: 0x1B8
	public UIInput monthDayPreminAccount; //Field offset: 0x1C0
	public UIToggle mouseCOntrollCheckbox; //Field offset: 0x1C8
	public UIInput oneDayPreminAccount; //Field offset: 0x1D0
	public UIInput playerIdInput; //Field offset: 0x1D8
	public UILabel playerPaymentTypeLabel; //Field offset: 0x1E0
	public UILabel ratingLabel; //Field offset: 0x1E8
	public UISlider ratingSlider; //Field offset: 0x1F0
	public UIToggle reviewCheckbox; //Field offset: 0x1F8
	public UIToggle serverTimeCheckbox; //Field offset: 0x200
	public UIToggle set60FpsCheckbox; //Field offset: 0x208
	public UIInput sevenDayPreminAccount; //Field offset: 0x210
	public UILabel socialUsername; //Field offset: 0x218
	public UIToggle spectatorModeCheckbox; //Field offset: 0x220
	public UILabel starterPackCooldown; //Field offset: 0x228
	public UILabel starterPackLive; //Field offset: 0x230
	public UIToggle strongDeivceCheckbox; //Field offset: 0x238
	public UIInput systemNotificationInput; //Field offset: 0x240
	public UIToggle tempGunCheckbox; //Field offset: 0x248
	public UIInput threeDayPreminAccount; //Field offset: 0x250
	public UIInput ticketsInput; //Field offset: 0x258
	public UIInput eventsInput; //Field offset: 0x260
	public UIInput bpExpInput; //Field offset: 0x268
	public UIInput bpChallengeInput; //Field offset: 0x270
	public UIInput itemsInput; //Field offset: 0x278
	public UIInput silverInput; //Field offset: 0x280
	public UIToggle trainingCheckbox; //Field offset: 0x288
	public UIToggle webSocketGui; //Field offset: 0x290
	public UIToggle consoleGui; //Field offset: 0x298
	public UIToggle dontShowLogGui; //Field offset: 0x2A0
	public UIToggle webSocketLogsInConsole; //Field offset: 0x2A8
	public UIToggle automaticallyShownBanners; //Field offset: 0x2B0
	public UIToggle testAuthorizationUrl; //Field offset: 0x2B8
	public UIToggle devAuthorizationUrl; //Field offset: 0x2C0
	[Header("For server progress")]
	public UILabel YourSocialId; //Field offset: 0x2C8
	public UILabel YourPlayerId; //Field offset: 0x2D0
	public UILabel BindedSocialId; //Field offset: 0x2D8
	public UILabel BindedPlayerId; //Field offset: 0x2E0
	public UILabel HavePlayServiceLogin; //Field offset: 0x2E8
	[Header("AdaptiveAutoAim")]
	public UIInput adaptiveAutoAimKillRateInput; //Field offset: 0x2F0
	public UIInput adaptiveAutoAimTimeLeftInput; //Field offset: 0x2F8
	[Space(10)]
	public UILabel GuiStyleLabel; //Field offset: 0x300
	[Header("Выставление меток читера")]
	public UIToggle giftFlag1; //Field offset: 0x308
	public UIToggle giftFlag2; //Field offset: 0x310
	public UIToggle giftFlag4; //Field offset: 0x318
	public UIToggle giftFlag8; //Field offset: 0x320
	public UIToggle giftFlag16; //Field offset: 0x328
	public UIToggle giftFlag32; //Field offset: 0x330
	public UIToggle giftFlag64; //Field offset: 0x338
	public UIToggle giftFlag128; //Field offset: 0x340
	public UIToggle giftFlag256; //Field offset: 0x348
	public UIToggle giftFlag512; //Field offset: 0x350
	public UILabel giftsValue; //Field offset: 0x358
	[Header("Соревнование")]
	public UIInput competitionAddPlayersCount; //Field offset: 0x360
	public UIInput competitionMinCups; //Field offset: 0x368
	public UIInput competitionMaxCups; //Field offset: 0x370
	[Space(10)]
	public UILabel signatureValue; //Field offset: 0x378
	[Space(10)]
	public MonoBehaviour accountTransferWindow; //Field offset: 0x380
	[Space(10)]
	public GameObject blockMessage; //Field offset: 0x388
	public UILabel blockMessageLabel; //Field offset: 0x390
	public UILabel lastDevice; //Field offset: 0x398

	public string 丂丂丅一丛丄东万丄
	{
		 set { } //Length: 138
	}

	public float 丂丆丒七七与丄丝丛
	{
		 get { } //Length: 134
		 set { } //Length: 167
	}

	public bool 丂东丐丑世东丗丒与
	{
		 set { } //Length: 139
	}

	public string 七上丅丅不与丐丗丑
	{
		 set { } //Length: 138
	}

	public string 丅丁丞丙一不丄丆丘
	{
		 set { } //Length: 138
	}

	public float 丆丞丄下丂丞丁丙不
	{
		 get { } //Length: 134
		 set { } //Length: 167
	}

	public string 万七丁丟业丏丝一丟
	{
		 set { } //Length: 132
	}

	public bool 万丘万世丕东丌丆丛
	{
		 get { } //Length: 128
		 set { } //Length: 136
	}

	public string 丈丂不一且上上丑世
	{
		 set { } //Length: 138
	}

	public string 丈专丈丒业丂丄丕东
	{
		 set { } //Length: 138
	}

	public string 三丑丆丛丕一一东不
	{
		 set { } //Length: 132
	}

	public float 三丟世专不丂丈专丒
	{
		 get { } //Length: 134
		 set { } //Length: 167
	}

	public string 下丂世丄丛且世丆三
	{
		 set { } //Length: 138
	}

	public int 下世丐专丒丌丞三一
	{
		 set { } //Length: 188
	}

	public string 丌七三丈专丌三业不
	{
		 set { } //Length: 154
	}

	public bool 丌丑一丌丕丙丛丛丄
	{
		 set { } //Length: 139
	}

	public float 不与丌上丑丌丝不与
	{
		 get { } //Length: 134
		 set { } //Length: 167
	}

	public int 与且且三丟上专下丌
	{
		 set { } //Length: 182
	}

	public float 丏丛七万一丑丘丝万
	{
		 get { } //Length: 134
		 set { } //Length: 167
	}

	internal float 丑下下上丝丛丌丒丑
	{
		internal get { } //Length: 128
		internal set { } //Length: 161
	}

	public string 丑丐丕与丗丁丘丘七
	{
		 set { } //Length: 132
	}

	public string 且不七丈万且丗不丐
	{
		 set { } //Length: 138
	}

	public bool 丕丁丑下东丏丗业丄
	{
		 set { } //Length: 139
	}

	public float 丕丘丞与东丏丒丌上
	{
		 get { } //Length: 134
		 set { } //Length: 167
	}

	public string 丕业丗东丞世七与丞
	{
		 set { } //Length: 138
	}

	public int 世丆丘且丂且丙丅七
	{
		 set { } //Length: 144
	}

	public string 世三丛专不丙丗七一
	{
		 set { } //Length: 171
	}

	public int 丘丌且丞丛一丑丙丙
	{
		 set { } //Length: 138
	}

	public bool 丘丛专且丛丌世丆丝
	{
		 set { } //Length: 139
	}

	public int 丙上丗世丆三丅与丅
	{
		 set { } //Length: 144
	}

	public bool 丙上且业不丟与丂丙
	{
		 set { } //Length: 139
	}

	public string 丙且丝七丙丗一丟丂
	{
		 set { } //Length: 138
	}

	public bool 业不丅丅丂丄万丂丌
	{
		 set { } //Length: 139
	}

	public bool 丛丕丁丕丞丐丆与丘
	{
		 set { } //Length: 139
	}

	public int 东下丘七丛丙三丐丅
	{
		 set { } //Length: 144
	}

	public string 丝下一丕丕丅上丆业
	{
		 set { } //Length: 138
	}

	public bool 丞丁丒丌丌一丁丑七
	{
		 set { } //Length: 139
	}

	public int 丞丏丐一丒丕丌丟万
	{
		 set { } //Length: 188
	}

	public string 丟一丄丝丐与丈东东
	{
		 set { } //Length: 138
	}

	public bool 丟丄丂且丑丘丕丏一
	{
		 set { } //Length: 139
	}

	public bool 丟丅东三万七丟丞丅
	{
		 get { } //Length: 128
		 set { } //Length: 136
	}

	public int 丟丘丘丛丞不业丄与
	{
		 set { } //Length: 144
	}

	public DeveloperConsoleView() { }

	private void Awake() { }

	public float get_ClanExperiencePercentage() { }

	public float get_ClanLevelPercentage() { }

	public float get_ExperiencePercentage() { }

	public float get_LeaguePercentage() { }

	public float get_LevelPercentage() { }

	public bool get_MemoryInfoActive() { }

	public float get_RatingPercentage() { }

	public bool get_ReviewActive() { }

	private void OnDestroy() { }

	public void set_AppVersionInput(string 丒丂丐丘丂三丅丐丕) { }

	public void set_BatteryLevelNotificationString(string 丒丂丐丘丂三丅丐丕) { }

	public void set_ClanExperienceLabel(string 丒丂丐丘丂三丅丐丕) { }

	public void set_ClanExperiencePercentage(float 丒丂丐丘丂三丅丐丕) { }

	public void set_ClanLevelLabel(string 丒丂丐丘丂三丅丐丕) { }

	public void set_ClanLevelPercentage(float 丒丂丐丘丂三丅丐丕) { }

	public void set_CoinsInput(int 丒丂丐丘丂三丅丐丕) { }

	public void set_Days(int 丒丂丐丘丂三丅丐丕) { }

	public void set_DevicePushTokenInput(string 丒丂丐丘丂三丅丐丕) { }

	public void set_EnemiesInCampaignInput(int 丒丂丐丘丂三丅丐丕) { }

	public void set_EnemiesInSurvivalWaveInput(int 丒丂丐丘丂三丅丐丕) { }

	public void set_EventInput(int 丒丂丐丘丂三丅丐丕) { }

	public void set_ExperienceLabel(string 丒丂丐丘丂三丅丐丕) { }

	public void set_ExperiencePercentage(float 丒丂丐丘丂三丅丐丕) { }

	public void set_GameGUIOffMode(bool 丒丂丐丘丂三丅丐丕) { }

	public void set_GemsInput(int 丒丂丐丘丂三丅丐丕) { }

	public void set_GraphicsDeviceType(string 丒丂丐丘丂三丅丐丕) { }

	public void set_IsPayingUser(bool 丒丂丐丘丂三丅丐丕) { }

	public void set_LastDevice(string 丒丂丐丘丂三丅丐丕) { }

	public void set_LeagueLabel(string 丒丂丐丘丂三丅丐丕) { }

	public void set_LeaguePercentage(float 丒丂丐丘丂三丅丐丕) { }

	public void set_LevelLabel(string 丒丂丐丘丂三丅丐丕) { }

	public void set_LevelPercentage(float 丒丂丐丘丂三丅丐丕) { }

	public void set_MemoryInfoActive(bool 丒丂丐丘丂三丅丐丕) { }

	public void set_PlayerIdInput(string 丒丂丐丘丂三丅丐丕) { }

	public void set_PlayerPaymentTypeLabel(string 丒丂丐丘丂三丅丐丕) { }

	public void set_RatingLabel(string 丒丂丐丘丂三丅丐丕) { }

	public void set_RatingPercentage(float 丒丂丐丘丂三丅丐丕) { }

	public void set_ReviewActive(bool 丒丂丐丘丂三丅丐丕) { }

	public void set_Set60FPSActive(bool 丒丂丐丘丂三丅丐丕) { }

	public void set_SetFBReward(bool 丒丂丐丘丂三丅丐丕) { }

	public void set_SetMouseControll(bool 丒丂丐丘丂三丅丐丕) { }

	public void set_SetSpectatorMode(bool 丒丂丐丘丂三丅丐丕) { }

	public void set_SilverInput(int 丒丂丐丘丂三丅丐丕) { }

	public void set_SocialIdInput(string 丒丂丐丘丂三丅丐丕) { }

	public void set_SocialUserName(string 丒丂丐丘丂三丅丐丕) { }

	public void set_StrongDevice(bool 丒丂丐丘丂三丅丐丕) { }

	public void set_SumExpLabel(string 丒丂丐丘丂三丅丐丕) { }

	public void set_TempGunActive(bool 丒丂丐丘丂三丅丐丕) { }

	public void set_TicketsInput(int 丒丂丐丘丂三丅丐丕) { }

	public void set_TrainingCompleted(bool 丒丂丐丘丂三丅丐丕) { }

	internal float 丈丙丟丞下专业丂且() { }

	internal void 专万三丌上不丈丟丟(float 丒丂丐丘丂三丅丐丕) { }

}
