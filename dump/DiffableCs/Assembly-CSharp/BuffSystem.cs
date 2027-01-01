//Type is in global namespace

internal sealed class BuffSystem : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<object, 专丝东丘丌丕三业不> <>9__60_0; //Field offset: 0x8
		public static Func<object, 丞丁上丆丗丒三世丞> <>9__61_0; //Field offset: 0x10
		public static Func<丕丄且丙丕三东专丂, Dictionary<string, object>> <>9__62_0; //Field offset: 0x18
		public static Func<丞丁上丆丗丒三世丞, int> <>9__63_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal Dictionary<string, object> 丂丙三丞业丄丘丘丆(丕丄且丙丕三东专丂 o) { }

		internal 专丝东丘丌丕三业不 丈丑丏且丌三丛丘丌(object e) { }

		internal int 与一丆丗丞丅七丗丙(丞丁上丆丗丒三世丞 o) { }

		internal 丞丁上丆丗丒三世丞 丗世专丟丞东丑丙专(object o) { }

	}

	private enum SituationBuffType
	{
		DebuffBeforeGun = 0,
		DebuffAfterGun = 1,
		TierLvlUp = 2,
		TryGunBuff = 3,
		BuyedTryGun = 4,
		Coin1 = 5,
		Coin7 = 6,
		Coin2 = 7,
		Coin3 = 8,
		Coin4 = 9,
		Coin5 = 10,
		Coin8 = 11,
		Gem1 = 12,
		Gem2 = 13,
		Gem3 = 14,
		Gem4 = 15,
		Gem5 = 16,
		Gem6 = 17,
		Gem7 = 18,
		Count = 19,
	}

	private enum 一丞万丆上专丂丘且
	{
		None = 0,
		NewPlayer = 1,
		OldPlayer = 2,
		Regular = 3,
	}

	private sealed class 一丞丘丟丌世丕丘丌 : IEqualityComparer<SituationBuffType>
	{

		public 一丞丘丟丌世丕丘丌() { }

		public bool Equals(SituationBuffType 丈丘专丁丒万丄丒丝, SituationBuffType 专丝丌不丞丁丕上丂) { }

		public int GetHashCode(SituationBuffType 丛且丈丕丅上下世不) { }

	}

	private class 丅且丏丘丅专与七丄
	{
		public int 丗三丁丛丐丛丒丛万; //Field offset: 0x10
		public SituationBuffType 丝下专丂下与丛东丏; //Field offset: 0x14
		public float 丘下上七世丌丄丑丙; //Field offset: 0x18
		public float 丘下专丙丕万丆丏丄; //Field offset: 0x1C
		public float 丐业丁丞不丕且与七; //Field offset: 0x20
		public float 业丕丙丒丏丑下丝七; //Field offset: 0x24

		public 丅且丏丘丅专与七丄(SituationBuffType 丝下专丂下与丛东丏, float 丘下上七世丌丄丑丙, float 丘下专丙丕万丆丏丄, float 丐业丁丞不丕且与七, int 丗三丁丛丐丛丒丛万) { }

		public 丅且丏丘丅专与七丄(Dictionary<string, object> 东丂与上丂专下下丄) { }

	}

	public class 专丝东丘丌丕三业不
	{
		public float 专世丑业丄丅丈丐东; //Field offset: 0x10
		public float 丘上丟丂丙且丆一东; //Field offset: 0x14
		public float 丄业不丝丄丑七丕与; //Field offset: 0x18
		public float 丌世万丛丄丝丝丕丝; //Field offset: 0x1C
		public float 丟七丒丐世且不丟三; //Field offset: 0x20
		public float 东丞丗下不丒丘丏不; //Field offset: 0x24
		public float 一万丏东丆丁七丂丑; //Field offset: 0x28
		public float 万丞上丑丗东万七丑; //Field offset: 0x2C
		public float 丏丙与丕丌业业丐三; //Field offset: 0x30
		public float 丈丁不七下丛丅一一; //Field offset: 0x34
		public float 丄丘一丄丗丑且三丄; //Field offset: 0x38

		public 专丝东丘丌丕三业不() { }

		public 专丝东丘丌丕三业不(Dictionary<string, object> 东丂与上丂专下下丄) { }

	}

	private class 丕丄且丙丕三东专丂
	{
		public 丅且丏丘丅专与七丄 且丗丘丟世丅丘丘业; //Field offset: 0x10
		private float 丕丑丞丂且不世专丘; //Field offset: 0x18
		public string 丁三丞丂丞与丝丞丝; //Field offset: 0x20

		public bool 丌丕下三丒七世丐丞
		{
			 get { } //Length: 99
		}

		public bool 丐与一专丂丗且万业
		{
			 get { } //Length: 51
		}

		public 丕丄且丙丕三东专丂(丅且丏丘丅专与七丄 且丗丘丟世丅丘丘业, string 丞丒东丑丐下丛万丐) { }

		public 丕丄且丙丕三东专丂(丅且丏丘丅专与七丄 且丗丘丟世丅丘丘业, string 丞丒东丑丐下丛万丐, float 世业丈世丗业业万丝) { }

		public bool 丅丑业丈上上丞七丛() { }

		public bool 三丅丌丛丞丕丛丈丄() { }

		public Dictionary<string, object> 丑万丞一且世丄丅丅() { }

	}

	private enum 丞丁上丆丗丒三世丞
	{
		None = 0,
		Kill = 1,
		Death = 2,
	}

	private static BuffSystem 丙丞三东丐丈下丛丝; //Field offset: 0x0
	internal const int 世丛业上丟丑丟丟且; //Field offset: 0x0
	internal const int 丘丆丒丗丂丙丛不万; //Field offset: 0x0
	private bool[] 丙业丞丝专丌丐且丛; //Field offset: 0x20
	private 专丝东丘丌丕三业不[] 丈丗东丄东丒一万丂; //Field offset: 0x28
	private Dictionary<SituationBuffType, 丅且丏丘丅专与七丄> 三丝三上下丗万丈三; //Field offset: 0x30
	private List<丕丄且丙丕三东专丂> 三丘丒上世不不专不; //Field offset: 0x38
	private 丕丄且丙丕三东专丂 不丝丅与丞丗丈且世; //Field offset: 0x40
	private 丕丄且丙丕三东专丂 丞丒东丑丐下丛万丐; //Field offset: 0x48
	private bool 三专三上业丂世丌丆; //Field offset: 0x50
	private bool 丐丝丕世丑东丌丅丄; //Field offset: 0x51
	private 一丞万丆上专丂丘且 丄丞丑丟丌丏丆丛下; //Field offset: 0x54
	private 丞丁上丆丗丒三世丞[] 丑丒丁丁丛不下丛丙; //Field offset: 0x58
	private bool 下丘且上丌丁万丒上; //Field offset: 0x60
	private bool 丙丁三七丏且七东与; //Field offset: 0x61
	private int 不专三丅且丟丛丞丌; //Field offset: 0x64
	private 丅且丏丘丅专与七丄 丘东世且世丅下上丄; //Field offset: 0x68
	private float 丏七丝东丂下丑丗东; //Field offset: 0x70
	private float 业丅丁丙丁丑与丅不; //Field offset: 0x74
	private bool 丟东且丂丝一一丕丌; //Field offset: 0x78
	public bool giveTryGun; //Field offset: 0x79
	public float timeForDiscount; //Field offset: 0x7C
	public int discountValue; //Field offset: 0x80
	private int 业东丁专万丐丌丌且; //Field offset: 0x84
	private int 不下万丒丆丑东世丄; //Field offset: 0x88
	private int 丘东丄丈世丙与三丂; //Field offset: 0x8C
	private float 不一丈丟三丞丌丙丐; //Field offset: 0x90
	private float 丒丙丘丌丏丙一丒丏; //Field offset: 0x94
	private float 丒丌与七世专专丟丙; //Field offset: 0x98
	private int 一丆丄与丂丐丂丗一; //Field offset: 0x9C
	private bool 丄丏万丆丅下丙丘丗; //Field offset: 0xA0
	private int 与不世丕不丆丙世与; //Field offset: 0xA4
	private float 丘下专丙丕万丆丏丄; //Field offset: 0xA8
	private float 丘下上七世丌丄丑丙; //Field offset: 0xAC
	private float 万丛丑丄东丑与上丘; //Field offset: 0xB0
	private readonly SituationBuffType[] 丟专世丕丙丄丙上丅; //Field offset: 0xB8
	private readonly SituationBuffType[] 东丏丑专丝七丄不丟; //Field offset: 0xC0

	internal static BuffSystem 丆丐丗丘与丒丟丛万
	{
		 get { } //Length: 288
	}

	public float 丈世世丒丅不丈丘丗
	{
		 get { } //Length: 189
	}

	private 专丝东丘丌丕三业不 丌丏业丄与丝上丐丁
	{
		 get { } //Length: 175
	}

	public bool 与丆丗万丗丌下上下
	{
		 get { } //Length: 8
	}

	public bool 东丗丞丑丝丁丄且丒
	{
		 get { } //Length: 8
	}

	public BuffSystem() { }

	private void Awake() { }

	public void BuffsActive(bool 丁丗世下七丒丑丏丒) { }

	public void CheckForPlayerBuff() { }

	public void DeathInteraction() { }

	public void EndRound() { }

	public bool get_haveAllInteractons() { }

	public bool get_haveFirstInteractons() { }

	public float get_weaponBuffValue() { }

	public float GetKillrateByInteractions() { }

	public bool haveBuffForWeapon(string 丁三丞丂丞与丝丞丝) { }

	public void KillInteraction() { }

	public void LogFirstBattlesResult(bool 丅丙上不且丝丁东丂) { }

	public void OnCurrencyBuyed(bool 丟丕丄丂丛三丌业丂, int 丒丐丑万丝丗七丕丑) { }

	public void OnGetProgress() { }

	public void OnGunBuyed() { }

	public void OnGunTakeOff() { }

	public void OnSomethingPurchased() { }

	public void OnTierLvlUp() { }

	public void OnTryGunBuyed(string 东与丑三丅丘业世东) { }

	public void PlayerLeaved() { }

	public void RemoveGunBuff() { }

	public void SetGetTryGun(string 东与丑三丅丘业世东) { }

	public void TryLoadConfig() { }

	private void 丂丏丝丝上且专丅丏(丞丁上丆丗丒三世丞 丁丗世下七丒丑丏丒) { }

	private void 丂丞丛丏不东丒三丝() { }

	private void 七丆丏丒丌东丏东专() { }

	private void 丅丆业丕三丞丏丐丘(SituationBuffType 丝下专丂下与丛东丏, string 上丟丆丝不丗丏丈世 = "") { }

	private void 丅下丁丛与丅专下上() { }

	private 专丝东丘丌丕三业不 丆丄丛丗丌上丏业丄() { }

	private void 万不丙丕丘与丗丕丙() { }

	private float 下世上丗丏丆丕丛丒() { }

	private void 与世丐丗丒丝世丄且(SituationBuffType 丝下专丂下与丛东丏) { }

	private void 丏丁三丐东上丘丒丑() { }

	private void 丐业丄三丛丐一丂丗(丞丁上丆丗丒三世丞 丁丗世下七丒丑丏丒) { }

	private float 丐东丕专业不七且万(float 丁丗世下七丒丑丏丒) { }

	internal static BuffSystem 且三上东一与上丝丂() { }

	private void 丙一丆下东丐丄下丅() { }

	private void 丙丘丄丂丛且业丗丁() { }

}
