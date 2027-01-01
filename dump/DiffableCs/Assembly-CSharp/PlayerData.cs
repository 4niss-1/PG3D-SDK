//Type is in global namespace

internal sealed class PlayerData
{
	internal class Accessory
	{
		[JsonProperty("type", NullValueHandling = NullValueHandling::Ignore (1))]
		internal string Type; //Field offset: 0x10
		[JsonProperty("name", NullValueHandling = NullValueHandling::Ignore (1))]
		internal string Name; //Field offset: 0x18
		[CanBeNull]
		[JsonProperty("skin", NullValueHandling = NullValueHandling::Ignore (1))]
		internal string Skin; //Field offset: 0x20

		internal Accessory() { }

		internal Accessory(int 丝下专丂下与丛东丏, string 丐丆不丞丕东丂不一 = null, string 且一丝且万三丒丘不 = null) { }

	}

	[JsonProperty("w", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Dictionary<string, int> wincount; //Field offset: 0x10
	[JsonProperty("onl", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Dictionary<string, object> online; //Field offset: 0x18
	[JsonProperty("scs", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Dictionary<int, int> scores; //Field offset: 0x20
	[JsonProperty("asc", NullValueHandling = NullValueHandling::Ignore (1))]
	internal List<Accessory> accessories; //Field offset: 0x28
	[JsonProperty("s", NullValueHandling = NullValueHandling::Ignore (1))]
	internal string Skin; //Field offset: 0x30
	[JsonProperty("sh", NullValueHandling = NullValueHandling::Ignore (1))]
	internal string SkinHash; //Field offset: 0x38
	[JsonProperty("a", NullValueHandling = NullValueHandling::Ignore (1))]
	internal string Avatar; //Field offset: 0x40
	[JsonProperty("pui", NullValueHandling = NullValueHandling::Ignore (1))]
	internal int PortraitItemIndex; //Field offset: 0x48
	[JsonProperty("pfui", NullValueHandling = NullValueHandling::Ignore (1))]
	internal int PortraitFrameItemIndex; //Field offset: 0x4C
	[JsonProperty("pbui", NullValueHandling = NullValueHandling::Ignore (1))]
	internal int ProfileBackgroundItemIndex; //Field offset: 0x50
	[JsonProperty("cn", NullValueHandling = NullValueHandling::Ignore (1))]
	internal string ClanName; //Field offset: 0x58
	[JsonProperty("cl", NullValueHandling = NullValueHandling::Ignore (1))]
	internal string ClanLogo; //Field offset: 0x60
	[JsonProperty("clh", NullValueHandling = NullValueHandling::Ignore (1))]
	internal string ClanLogoHash; //Field offset: 0x68
	[JsonProperty("ic", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> IdClan; //Field offset: 0x70
	[JsonProperty("cci", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> ClanCreatorId; //Field offset: 0x78
	[JsonProperty("cv", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> ClanVersion; //Field offset: 0x80
	[JsonProperty("crn", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> ClanRank; //Field offset: 0x88
	[JsonProperty("crl", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> ClanRole; //Field offset: 0x90
	[JsonProperty("n", NullValueHandling = NullValueHandling::Ignore (1))]
	internal string Nick; //Field offset: 0x98
	[JsonProperty("f", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> Friends; //Field offset: 0xA0
	[JsonProperty("rl", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> Role; //Field offset: 0xA8
	[JsonProperty("lv", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> Level; //Field offset: 0xB0
	[JsonProperty("c", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> Cups; //Field offset: 0xB8
	[JsonProperty("li", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> LeagueId; //Field offset: 0xC0
	[JsonProperty("if", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> IdFacebook; //Field offset: 0xC8
	[JsonProperty("v", NullValueHandling = NullValueHandling::Ignore (1))]
	internal string Version; //Field offset: 0xD0
	[JsonProperty("isl", NullValueHandling = NullValueHandling::Ignore (1))]
	internal bool IsSeasonLobby; //Field offset: 0xD8
	[JsonProperty("ll", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> LobbyLikes; //Field offset: 0xDC
	[JsonProperty("l", NullValueHandling = NullValueHandling::Ignore (1))]
	internal List<string> Lobby; //Field offset: 0xE8
	[JsonProperty("wc", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> WeaponsCount; //Field offset: 0xF0
	[JsonProperty("gc", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> GadgetsCount; //Field offset: 0xF8
	[JsonProperty("pc", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> PetsCount; //Field offset: 0x100
	[JsonProperty("avc", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> AvatarsCount; //Field offset: 0x108
	[JsonProperty("sc", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> SetsCount; //Field offset: 0x110
	[JsonProperty("ldt", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> LastOnlineTime; //Field offset: 0x118
	[JsonProperty("tws", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> TotalWins; //Field offset: 0x120
	[JsonProperty("ws", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> Wins; //Field offset: 0x128
	[JsonProperty("kl", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> Kills; //Field offset: 0x130
	[JsonProperty("ac", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<float> Accuracy; //Field offset: 0x138
	[JsonProperty("klr", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<float> Killrate; //Field offset: 0x140
	[JsonProperty("hds", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> Headshots; //Field offset: 0x148
	[JsonProperty("ms", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> Matches; //Field offset: 0x150
	[JsonProperty("wns", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> Winstreaks; //Field offset: 0x158
	[JsonProperty("kls", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> Killstreaks; //Field offset: 0x160
	[JsonProperty("sws", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> SeasonWins; //Field offset: 0x168
	[JsonProperty("skl", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> SeasonKills; //Field offset: 0x170
	[JsonProperty("sac", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<float> SeasonAccuracy; //Field offset: 0x178
	[JsonProperty("sklr", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<float> SeasonKillrate; //Field offset: 0x180
	[JsonProperty("sms", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> SeasonMatches; //Field offset: 0x188
	[JsonProperty("swns", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> SeasonWinstreaks; //Field offset: 0x190
	[JsonProperty("pw", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> PrimaryWeaponIndex; //Field offset: 0x198
	[JsonProperty("bw", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> BackupWeaponIndex; //Field offset: 0x1A0
	[JsonProperty("mw", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> MeleeWeaponIndex; //Field offset: 0x1A8
	[JsonProperty("spw", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> SpecialWeaponIndex; //Field offset: 0x1B0
	[JsonProperty("snw", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> SniperWeaponIndex; //Field offset: 0x1B8
	[JsonProperty("prw", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> PremiumWeaponIndex; //Field offset: 0x1C0
	[JsonProperty("pt", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> PetIndex; //Field offset: 0x1C8
	[JsonProperty("rd", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<int> RegistrationDate; //Field offset: 0x1D0
	[JsonProperty("va", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<bool> HasVeteranAchievement; //Field offset: 0x1D8
	internal PlayerStats GmhTournamentStats; //Field offset: 0x1E0
	[JsonProperty("gmhd", NullValueHandling = NullValueHandling::Ignore (1))]
	internal string GmhTournamentData; //Field offset: 0x1E8

	internal Nullable<int> ArmorIndex
	{
		 get { } //Length: 414
	}

	internal bool HasPortrait
	{
		 get { } //Length: 104
	}

	internal bool HasPortraitFrame
	{
		 get { } //Length: 104
	}

	internal bool HasProfileBackground
	{
		 get { } //Length: 104
	}

	public PlayerData() { }

	internal Nullable<int> get_ArmorIndex() { }

	internal bool get_HasPortrait() { }

	internal bool get_HasPortraitFrame() { }

	internal bool get_HasProfileBackground() { }

}
