//Type is in global namespace

internal sealed class BuffSystem : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Object, 丝丅世丛丈丌丟东上> <>9__60_0; //Field offset: 0x8
		public static Func<Object, 丄丛丑与与丐业不丟> <>9__61_0; //Field offset: 0x10
		public static Func<丙专丒七与丟丟丏丕, Dictionary`2<String, Object>> <>9__62_0; //Field offset: 0x18
		public static Func<丄丛丑与与丐业不丟, Int32> <>9__63_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal 丄丛丑与与丐业不丟 丏一下丛与三丒东丑(object o) { }

		internal Dictionary<String, Object> 丙丁丞一丟丑下不与(丙专丒七与丟丟丏丕 o) { }

		internal int 东丁下与下不丂丁三(丄丛丑与与丐业不丟 o) { }

		internal 丝丅世丛丈丌丟东上 丟丞专不丄丗丙丛丛(object e) { }

	}

	private enum SituationBuffType : int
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

	private sealed class 丁一丘七丏专专东不 : IEqualityComparer<SituationBuffType>
	{

		public 丁一丘七丏专专东不() { }

		public override bool Equals(SituationBuffType 且三业与丅一丐丒丝, SituationBuffType 丞丘丞丒丅三三丞丅) { }

		public override int GetHashCode(SituationBuffType 丅丆丏丄七丂丑世七) { }

	}

	private enum 丄丛丑与与丐业不丟 : int
	{
		None = 0,
		Kill = 1,
		Death = 2,
	}

	private class 丅不丆东丁丞丒丆丗
	{
		public int 业丛丕下一业丒丞丂; //Field offset: 0x10
		public SituationBuffType 丟丆丆丐丝丙万丑且; //Field offset: 0x14
		public float 东丕三丅丞丛丗丄上; //Field offset: 0x18
		public float 丆世丌丞丏东丏与丅; //Field offset: 0x1C
		public float 丄且丙丐上丞丅且丅; //Field offset: 0x20
		public float 三丕世与下丅丕专一; //Field offset: 0x24

		public 丅不丆东丁丞丒丆丗(SituationBuffType 丟丆丆丐丝丙万丑且, float 东丕三丅丞丛丗丄上, float 丆世丌丞丏东丏与丅, float 丄且丙丐上丞丅且丅, int 业丛丕下一业丒丞丂) { }

		public 丅不丆东丁丞丒丆丗(Dictionary<String, Object> 世业丛丗上丄丅三丈) { }

	}

	private enum 丑丂丝专丛丗不丆且 : int
	{
		None = 0,
		NewPlayer = 1,
		OldPlayer = 2,
		Regular = 3,
	}

	private class 丙专丒七与丟丟丏丕
	{
		public 丅不丆东丁丞丒丆丗 丂不万丛不且七且一; //Field offset: 0x10
		private float 一丐且丗丅万丝三丑; //Field offset: 0x18
		public string 三丞丂丆三业专丂丈; //Field offset: 0x20

		public bool 丅丅丆丝丆丟丄不三
		{
			 get { } //Length: 51
		}

		public bool 丑丅丆丅丑上丁上丒
		{
			 get { } //Length: 99
		}

		public 丙专丒七与丟丟丏丕(丅不丆东丁丞丒丆丗 丂不万丛不且七且一, string 万丌下丌东丑丑丂业) { }

		public 丙专丒七与丟丟丏丕(丅不丆东丁丞丒丆丗 丂不万丛不且七且一, string 万丌下丌东丑丑丂业, float 丂丗丒三丌丂下丈丕) { }

		public bool 丆丈丞丌丘丐丂丝丕() { }

		public Dictionary<String, Object> 丈丞丁丞东丁丅下丐() { }

		public bool 丟不丈丞丁且与丁丂() { }

	}

	internal class 丝丅世丛丈丌丟东上
	{
		public float 丂不丝上丄下丆丂七; //Field offset: 0x10
		public float 不万丞丛且与丗与丏; //Field offset: 0x14
		public float 丂丂丗丂丏丒丏丏丝; //Field offset: 0x18
		public float 东专世丁与丕与一丘; //Field offset: 0x1C
		public float 丙万丆丅不丗业下丟; //Field offset: 0x20
		public float 丒丄丈丌丘七丐丈丙; //Field offset: 0x24
		public float 丈不丝下丈与业丏丒; //Field offset: 0x28
		public float 丝丕丒丆专丌丒东东; //Field offset: 0x2C
		public float 不丏东七丑丆丌不丌; //Field offset: 0x30
		public float 丂丗丄丝丆丑万丝丘; //Field offset: 0x34
		public float 下丅三丑丅丙丛与世; //Field offset: 0x38

		public 丝丅世丛丈丌丟东上() { }

		public 丝丅世丛丈丌丟东上(Dictionary<String, Object> 世业丛丗上丄丅三丈) { }

	}

	private static BuffSystem 丏世丑丌且丂业丒世; //Field offset: 0x0
	internal const int 丟丑下业且丝东丗专; //Field offset: 0x0
	internal const int 丝丈丌世丈丘丈不万; //Field offset: 0x0
	private Boolean[] 丞不丙丂丟丐丂东丏; //Field offset: 0x20
	private 丝丅世丛丈丌丟东上[] 一丏下丒与且丙丙丈; //Field offset: 0x28
	private Dictionary<SituationBuffType, 丅不丆东丁丞丒丆丗> 丏丆丝下丏东东专丕; //Field offset: 0x30
	private List<丙专丒七与丟丟丏丕> 丕丛丘丕丌与且万业; //Field offset: 0x38
	private 丙专丒七与丟丟丏丕 一丐业丐丙丞业上丑; //Field offset: 0x40
	private 丙专丒七与丟丟丏丕 万丌下丌东丑丑丂业; //Field offset: 0x48
	private bool 丁丝丞丕一丂丝丞与; //Field offset: 0x50
	private bool 东专且丄与丏业丕三; //Field offset: 0x51
	private 丑丂丝专丛丗不丆且 世丐丏丛东丈丒与万; //Field offset: 0x54
	private 丄丛丑与与丐业不丟[] 丄万三丝七丘一下丅; //Field offset: 0x58
	private bool 丁丛丅丞专丏三丆丐; //Field offset: 0x60
	private bool 丙丐下业丟丘丗丄丕; //Field offset: 0x61
	private int 上丛不丂丗丒丌丂丞; //Field offset: 0x64
	private 丅不丆东丁丞丒丆丗 且丆丗丟与丞丞丄三; //Field offset: 0x68
	private float 丕丞上且丛丝丟三丕; //Field offset: 0x70
	private float 与丙丟万丟专万丒丗; //Field offset: 0x74
	private bool 丟丌三丙丆丌丆丞业; //Field offset: 0x78
	public bool giveTryGun; //Field offset: 0x79
	public float timeForDiscount; //Field offset: 0x7C
	public int discountValue; //Field offset: 0x80
	private int 丕一丗丞万东东七不; //Field offset: 0x84
	private int 三丘丈丛丆与丝上上; //Field offset: 0x88
	private int 世不丛万丟一丌万业; //Field offset: 0x8C
	private float 业世下丐丒丐东丆丟; //Field offset: 0x90
	private float 万丈与一丙丙丗丛三; //Field offset: 0x94
	private float 丁丈一世上丒丝业丆; //Field offset: 0x98
	private int 东丄下与丐丒丞丙与; //Field offset: 0x9C
	private bool 丏丌且丑丙东上丕丙; //Field offset: 0xA0
	private int 与专丝世七下丗丌一; //Field offset: 0xA4
	private float 丆世丌丞丏东丏与丅; //Field offset: 0xA8
	private float 东丕三丅丞丛丗丄上; //Field offset: 0xAC
	private float 丙与丌与丘丐丘丌丞; //Field offset: 0xB0
	private readonly SituationBuffType[] 丅下三丗丕丁丆丙三; //Field offset: 0xB8
	private readonly SituationBuffType[] 七丞丟丁且不不丏丌; //Field offset: 0xC0

	internal static BuffSystem 三丄丌丛丏丅与丗丏
	{
		internal get { } //Length: 288
	}

	public float 三东丄三丆丞世不下
	{
		 get { } //Length: 189
	}

	public bool 上丞七丛丐世丆丈丌
	{
		 get { } //Length: 8
	}

	public bool 专丁丈不丗专丂东与
	{
		 get { } //Length: 8
	}

	private 丝丅世丛丈丌丟东上 丗丑丁丑丈丏下丟丛
	{
		private get { } //Length: 175
	}

	public BuffSystem() { }

	private void Awake() { }

	public void BuffsActive(bool 丒丂丐丘丂三丅丐丕) { }

	public void CheckForPlayerBuff() { }

	public void DeathInteraction() { }

	public void EndRound() { }

	public bool get_haveAllInteractons() { }

	public bool get_haveFirstInteractons() { }

	public float get_weaponBuffValue() { }

	public float GetKillrateByInteractions() { }

	public bool haveBuffForWeapon(string 三丞丂丆三业专丂丈) { }

	public void KillInteraction() { }

	public void LogFirstBattlesResult(bool 丟东丌丄一丕丂三丂) { }

	public void OnCurrencyBuyed(bool 丛且丗东东上丑一丆, int 丄三东丂丘丅丅丄一) { }

	public void OnGetProgress() { }

	public void OnGunBuyed() { }

	public void OnGunTakeOff() { }

	public void OnSomethingPurchased() { }

	public void OnTierLvlUp() { }

	public void OnTryGunBuyed(string 丕丘专丝万丟丂丐丟) { }

	public void PlayerLeaved() { }

	public void RemoveGunBuff() { }

	public void SetGetTryGun(string 丕丘专丝万丟丂丐丟) { }

	public void TryLoadConfig() { }

	internal static BuffSystem 一世丝东丒与丗且丘() { }

	private void 万七不且上丝丒丂丏(丄丛丑与与丐业不丟 丒丂丐丘丂三丅丐丕) { }

	private float 万三丝丟丕丁东丁丅() { }

	private void 万丐七丅业丟丐丄东(丄丛丑与与丐业不丟 丒丂丐丘丂三丅丐丕) { }

	private void 三丆丑上专丐丁丆东() { }

	private void 与万三丏与一丌丂丑() { }

	private void 丑丐丏丏丁丝丝丛丂() { }

	private void 丒丒丑丅七丏下丝丏(SituationBuffType 丟丆丆丐丝丙万丑且, string 且丙丌丒东丘世万丛 = "") { }

	private void 专丄丅丝丟丙丟世丅() { }

	private float 专与丈丞丛七专七万(float 丒丂丐丘丂三丅丐丕) { }

	private void 丗与业丐丆丐一丈丏() { }

	private void 丗丗丅专业与丄丏丕() { }

	private void 且丛东丈东丞丝丑丗() { }

	private 丝丅世丛丈丌丟东上 世东丗丛丈丌丑丈七() { }

	private void 丘丌与专不与丗丑丂(SituationBuffType 丟丆丆丐丝丙万丑且) { }

}
