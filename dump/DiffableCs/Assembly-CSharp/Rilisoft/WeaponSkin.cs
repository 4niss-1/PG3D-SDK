namespace Rilisoft;

public class WeaponSkin
{
	public enum 丆下丁丞丁丙不且丐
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
	public 丆下丁丞丁丙不且丐 serverID; //Field offset: 0x10
	public string Lkey; //Field offset: 0x18
	public int Price; //Field offset: 0x20
	public 上不丐丟万丆丄专丘 Currency; //Field offset: 0x24
	public RatingLeague ForLeague; //Field offset: 0x28
	public string ShaderName; //Field offset: 0x30
	public WeaponSkinTexture[] Textures; //Field offset: 0x38
	public string[] ToWeapons; //Field offset: 0x40

	public string Id
	{
		 get { } //Length: 83
	}

	private static WeaponSkin() { }

	public WeaponSkin() { }

	public string get_Id() { }

	internal static WeaponSkin 丄业东不丛不丂丁丏(GameObject 七丙丛丕丘七且丒不, string 不丟丏丑丆丄丝丛丑, int 丘且丁丄丈丗丆丒与, 上不丐丟万丆丄专丘 丟七且丞丛东丗三丘, string 丏丕丒丘且一丈丈下) { }

	public bool 下丝丟丝业丟丆丏丘(string 东与丑三丅丘业世东) { }

	public bool 不专丄丙七丌丒丄丈(GameObject 七丙丛丕丘七且丒不) { }

	public bool 专丐万世丈丕丁业丒(GameObject 七丙丛丕丘七且丒不) { }

	public static string 世丂丗一东丆丙上与(string 丕丂东丄丈三丟丙七) { }

}
