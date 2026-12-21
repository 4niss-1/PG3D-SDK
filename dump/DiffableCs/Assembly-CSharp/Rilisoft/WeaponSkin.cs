namespace Rilisoft;

public class WeaponSkin
{
	internal enum 上业丑丄丙丈丝丑丛 : int
	{
		Non = 0,
		weaponskin_steam_revolver = 1,
		weaponskin_peacemaker = 2,
		weaponskin_acid_canon = 3,
		weaponskin_prototype = 4,
		weaponskin_toy_bomber = 5,
		weaponskin_antihero_rifle = 6,
		weaponskin_dragon_breath = 7,
		weaponskin_loud_piggy = 8,
		weaponskin_ghost_lantern = 9,
		weaponskin_shotgun_pistol = 10,
		weaponskin_secret_forces_rifle = 11,
		weaponskin_storm_hammer = 12,
		weaponskin_mega_gun = 13,
		weaponskin_anime_schtye = 14,
		weaponskin_neutralizer = 15,
		weaponskin_lab_oneshot = 16,
		weaponskin_future_police_rifle = 17,
	}

	private static Regex _regex; //Field offset: 0x0
	public 上业丑丄丙丈丝丑丛 serverID; //Field offset: 0x10
	public string Lkey; //Field offset: 0x18
	public int Price; //Field offset: 0x20
	public 丏丌且丏丄不丗三专 Currency; //Field offset: 0x24
	public RatingLeague ForLeague; //Field offset: 0x28
	public string ShaderName; //Field offset: 0x30
	public WeaponSkinTexture[] Textures; //Field offset: 0x38
	public String[] ToWeapons; //Field offset: 0x40

	public string Id
	{
		 get { } //Length: 83
	}

	private static WeaponSkin() { }

	public WeaponSkin() { }

	public string get_Id() { }

	public bool 丂业与丆丒丏下丈丒(GameObject 东丂东下丂与下丂与) { }

	public bool 不三业丌丒万万丟丏(string 丕丘专丝万丟丂丐丟) { }

	public bool 丙世世丗丑丁丆丆七(GameObject 东丂东下丂与下丂与) { }

	internal static WeaponSkin 丙丘丆丂万丈丅专且(GameObject 东丂东下丂与下丂与, string 丅丐丝与一丌丛丑丒, int 丕业丕丄三丏丗七专, 丏丌且丏丄不丗三专 丘万丗丙丆丟丒丂万, string 丆丕丞且丝上丏三不) { }

	public static string 丝丘丝丐丘三丁七丅(string 下业三丑万世与丒万) { }

}
