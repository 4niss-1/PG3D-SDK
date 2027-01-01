namespace NewWeaponSystem;

[DisallowMultipleComponent]
public class WeaponContainer : PGBehaviour
{
	[Header("Identity")]
	[SerializeField]
	[Tooltip("Stable name used as a key in dictionaries like Player_move_c.lastShootTimes.")]
	private string weaponName; //Field offset: 0x50
	[Header("Timing")]
	[SerializeField]
	private float lengthShot; //Field offset: 0x58
	[SerializeField]
	private float bulletDelay; //Field offset: 0x5C
	[Header("Ammo Settings")]
	[SerializeField]
	private int ammoInClip; //Field offset: 0x60
	[SerializeField]
	private int initialAmmo; //Field offset: 0x64
	[SerializeField]
	private int maxAmmo; //Field offset: 0x68
	public int AmmoFromBonus; //Field offset: 0x6C
	[Header("Behaviour flags")]
	[SerializeField]
	private bool isDoubleShot; //Field offset: 0x70
	[SerializeField]
	private bool isMelee; //Field offset: 0x71
	[SerializeField]
	private bool loseFlagWhenShoot; //Field offset: 0x72
	[SerializeField]
	private bool loopShootSound; //Field offset: 0x73
	private List<WeaponComponent> 丑丐丘丅丞丗下七丄; //Field offset: 0x78
	[SerializeField]
	private WeaponSounds legacyWeaponSounds; //Field offset: 0x80
	private InstantReloadComponent 丒丅丘丂丅丑丙丏丏; //Field offset: 0x88
	public bool isZooming; //Field offset: 0x90
	public 丈且丙丄下世丄世七 TypeDead; //Field offset: 0x94

	public string 一丗丝丑丄上丟一不
	{
		 get { } //Length: 5
	}

	public bool 丁上三丌丈丘世丝丆
	{
		 get { } //Length: 33
	}

	public bool 丁且万下七丁丁业丏
	{
		 get { } //Length: 33
	}

	public AudioClip 丂七丕且丆丞丕丒下
	{
		 get { } //Length: 35
	}

	internal int 丂万丈丛不丆丂丑丟
	{
		 get { } //Length: 4
	}

	public bool 丂东丒上丌东丆丐丏
	{
		 get { } //Length: 33
	}

	public bool 丂丟丅丒东丌丑丘丄
	{
		 get { } //Length: 33
	}

	public string 七万下三不丄专丈上
	{
		 get { } //Length: 35
	}

	public CurseWeaponComponent 七下上丂丈丞丞世丘
	{
		 get { } //Length: 57
	}

	public AudioClip 丄一上丁丕万丛丌三
	{
		 get { } //Length: 35
	}

	internal StunResistWeaponComponent 丄丏丕丙丅丄丛下丅
	{
		 get { } //Length: 57
	}

	public bool 丄丛业丘业三丙七三
	{
		 get { } //Length: 5
	}

	public int 丄丞丑万三丐上且丁
	{
		 get { } //Length: 32
	}

	public bool 丅丈下下丐丅丝丗与
	{
		 get { } //Length: 35
	}

	internal PoisonShotEffectWeaponComponent 丅丑三业且丗三丈且
	{
		 get { } //Length: 57
	}

	public bool 丅丙丙丞丙丘丞丑东
	{
		 get { } //Length: 33
	}

	public float 丆丈万丁丁丅不丏丕
	{
		 get { } //Length: 6
	}

	public bool 丆三三业下且丆丅世
	{
		 get { } //Length: 25
	}

	public List<BulletSpawnPoint> 万丁不与七且丐专丌
	{
		 get { } //Length: 33
	}

	public bool 万上丙丗且且专丞丙
	{
		 get { } //Length: 33
	}

	public int 万丛丝丕丝丛一业业
	{
		 get { } //Length: 4
	}

	public float 丈丛万且丌且丆且三
	{
		 get { } //Length: 34
	}

	public bool 丈丟东丑丝丞东丟且
	{
		 get { } //Length: 44
	}

	public StunWeaponComponent 三丄业丛上业不不不
	{
		 get { } //Length: 57
	}

	public SlowdownWeaponComponent 三丙丘丗丘万丟与丂
	{
		 get { } //Length: 57
	}

	public bool 上丂丏七东三与丝万
	{
		 get { } //Length: 33
	}

	public bool 上丆丐丏丘丂与丄丑
	{
		 get { } //Length: 33
	}

	public bool 上下丏上丐丅七下万
	{
		 get { } //Length: 33
	}

	public BreakoutWeaponComponent 上且丘丘丁丆一丌上
	{
		 get { } //Length: 57
	}

	private ItemRecord 上丞业丄丗丘且丛不
	{
		 get { } //Length: 145
	}

	public float 下丁业三丄丗上七丁
	{
		 get { } //Length: 35
	}

	public Vector2 下三且下世且东七丙
	{
		 get { } //Length: 35
	}

	public bool 下不丞丏丌上丛下丙
	{
		 get { } //Length: 33
	}

	public float 下丕丆不丝业丞丗丂
	{
		 get { } //Length: 34
	}

	public bool 下丞下丟丐丘专丑丕
	{
		 get { } //Length: 5
	}

	public bool 丌一上丒丂丞丈专丂
	{
		 get { } //Length: 84
	}

	public float 丌丈丘丒丁三丆丌三
	{
		 get { } //Length: 35
	}

	public bool 与不三万一一丂丕不
	{
		 get { } //Length: 33
	}

	public int 与业东丛丘丅七丛丏
	{
		 get { } //Length: 4
	}

	public int 与丛万丁丕丞丏上丙
	{
		 get { } //Length: 29
	}

	public bool 丏东东世丒丁丟丛万
	{
		 get { } //Length: 33
	}

	public bool 丐万丐丛丑七专且丁
	{
		 get { } //Length: 33
	}

	public bool 丐丒丐丄丆且东丝东
	{
		 get { } //Length: 33
	}

	public bool 丐丗丄丗一专丌专三
	{
		 get { } //Length: 33
	}

	public bool 丐丘东下丘丙万万丅
	{
		 get { } //Length: 33
	}

	public float 丑丆丂丌丟丑丝丗上
	{
		 get { } //Length: 2963
	}

	public AbsorptionWeaponComponent 丑万丄丝丆一丈丌丑
	{
		 get { } //Length: 57
	}

	public BlindWeaponComponent 丑丈世东丒丈一丒三
	{
		 get { } //Length: 57
	}

	public bool 丑丟专丟丟丕世与与
	{
		 get { } //Length: 33
	}

	public float 丑丟且与一与东不丞
	{
		 get { } //Length: 35
	}

	public bool 丒丒且丑丏东丒世下
	{
		 get { } //Length: 5
	}

	public ItemRecord 丒且丏丟丛下三七下
	{
		 get { } //Length: 35
	}

	public bool 丒丟丐丘东丈丕丆且
	{
		 get { } //Length: 33
	}

	public MinigunController 专三丈丙丘一东世七
	{
		 get { } //Length: 33
	}

	public bool 专世丝一丏丑丌丄丙
	{
		 get { } //Length: 33
	}

	public AudioClip 专丞且丞三丁丂丂丙
	{
		 get { } //Length: 35
	}

	public WeaponReloadEffect[] 丗丐万且丁七丅丈丘
	{
		 get { } //Length: 33
	}

	public bool 且丆丁且丈业丑丑丛
	{
		 get { } //Length: 35
	}

	public int 且与万丞丟丝丙丕世
	{
		 get { } //Length: 32
	}

	public bool 且丐上东七丏世丟丆
	{
		 get { } //Length: 33
	}

	public bool 且业丁丅不丑丅丐丄
	{
		 get { } //Length: 33
	}

	public float 世丄七世且上三丐不
	{
		 get { } //Length: 34
	}

	public bool 世不丝丁丑且丙丛丑
	{
		 get { } //Length: 33
	}

	public float 世专丄丆业上下世丆
	{
		 get { } //Length: 34
	}

	public float 世业丙与丐丕万专丛
	{
		 get { } //Length: 34
	}

	public CharmingWeaponComponent 世丞专丅上下丆世东
	{
		 get { } //Length: 57
	}

	public bool 丘一丐不丟丝丁世三
	{
		 get { } //Length: 33
	}

	public bool 丘不丐东世业丝与丞
	{
		 get { } //Length: 106
	}

	public float 丙丂不丁上上东丑丌
	{
		 get { } //Length: 44
	}

	public float 丙上丏丄丞且丝丐丈
	{
		 get { } //Length: 34
	}

	public int 丙丐丂业丞丑且丂万
	{
		 get { } //Length: 32
	}

	public bool 丙丗三丈丕丄丅与丂
	{
		 get { } //Length: 33
	}

	public bool 业丅三丝东万丐不东
	{
		 get { } //Length: 33
	}

	public bool 业丈三上上丆丄业丕
	{
		 get { } //Length: 33
	}

	public int 业上上丙与丁丗上专
	{
		 get { } //Length: 32
	}

	public bool 丛一丆不与丐丘东三
	{
		 get { } //Length: 33
	}

	public bool 丛丂丁丕丌丘不三丏
	{
		 get { } //Length: 33
	}

	public GameObject 丛七不丛专丈七丆万
	{
		 get { } //Length: 35
	}

	public float 丛上且专业丌丅丄东
	{
		 get { } //Length: 6
	}

	public 丛丕丛丙丘下丞万专 丛丕丛丙丘下丞万专
	{
		 get { } //Length: 32
	}

	public bool 丛丙不丑丗丞下下丅
	{
		 get { } //Length: 35
	}

	private WeaponSounds 东丏下七上丞丅且丒
	{
		 get { } //Length: 153
	}

	public bool 丝丁上专一丑下专丞
	{
		 get { } //Length: 33
	}

	public bool 丝世丑丐世丞业丗上
	{
		 get { } //Length: 33
	}

	public bool 丞丙东丝丛七丅七丈
	{
		 get { } //Length: 33
	}

	public bool 丟一下上丐丑丂丒丕
	{
		 get { } //Length: 33
	}

	public WeaponUltimateAbility 丟三下丂丟丂丈丄丝
	{
		 get { } //Length: 33
	}

	public bool 丟丝丘丂上七丅丞丘
	{
		 get { } //Length: 5
	}

	public WeaponContainer() { }

	public void ApplyFeedbackShotImpulse() { }

	private void Awake() { }

	public bool CheckRailgunAvailable(bool 不丗丏丝丂上业专不) { }

	public void Fire() { }

	public AbsorptionWeaponComponent get_AbsorptionModule() { }

	public int get_AmmoInClip() { }

	public GameObject get_AnimationObject() { }

	public bool get_Bazooka() { }

	public bool get_BazookaUltimateShoot() { }

	public BlindWeaponComponent get_BlindModule() { }

	public BreakoutWeaponComponent get_BreakoutModule() { }

	public float get_BulletDelay() { }

	public bool get_BulletExplode() { }

	public List<BulletSpawnPoint> get_BulletSpawnPoints() { }

	public bool get_CanAffectAllies() { }

	public int get_CategoryNabor() { }

	public AudioClip get_ChargedShootClip() { }

	public CharmingWeaponComponent get_CharmingModule() { }

	public int get_CountShots() { }

	public CurseWeaponComponent get_CurseModule() { }

	public float get_DamageMultiplier() { }

	public float get_DamageMultiplierAfterHeadshot() { }

	public bool get_Flamethrower() { }

	public bool get_Freezer() { }

	public bool get_Harpoon() { }

	public bool get_HasIfIsZoom() { }

	public bool get_HasStockModule() { }

	public bool get_HaveUltimate() { }

	public bool get_Healer() { }

	public bool get_IgnoreBarrier() { }

	public int get_InitialAmmoWithEffectsApplied() { }

	public bool get_Is3CatSpam() { }

	public bool get_IsBerserk() { }

	public bool get_IsBoostDamageInSpeed() { }

	public bool get_IsChargeOrbital() { }

	public bool get_IsDash() { }

	public bool get_IsDoubleShot() { }

	public bool get_IsDoubleSyncShot() { }

	public bool get_IsIgnoreIgnoreDamage() { }

	public bool get_IsIncreasedDamageFromHeadShot() { }

	public bool get_IsIncreasedDamageFromKill() { }

	public bool get_IsLoopShoot() { }

	public bool get_IsLoopShootSound() { }

	public bool get_IsMechWeapon() { }

	public bool get_IsMelee() { }

	public bool get_IsMeleeShotAndReloaded() { }

	public bool get_IsOpticalChainDamage() { }

	public bool get_IsOpticalDamage() { }

	public bool get_IsPoisoning() { }

	public bool get_IsRoundMelee() { }

	public bool get_IsSectorsAOE() { }

	public bool get_IsShotGun() { }

	public bool get_IsShotMelee() { }

	public bool get_IsStun() { }

	public ItemRecord get_ItemRecord() { }

	public float get_LengthShot() { }

	public bool get_LoopShootSound() { }

	public bool get_LoseFlagWhenShoot() { }

	public int get_MaxStackIncreasedDamage() { }

	public int get_MaxStackIncreasedDamageAfterHeadshot() { }

	public int get_MeleePunchesCount() { }

	public MinigunController get_MinigunController() { }

	public float get_ModuleRangeMultiplier() { }

	public string get_PrefabName() { }

	public float get_RadiusRoundMelee() { }

	public float get_Range() { }

	public WeaponReloadEffect[] get_ReloadEffects() { }

	public Vector2 get_ScopeStartZone() { }

	public float get_SectorsAOERadiusSectorsAoE() { }

	public bool get_SeriesShoot() { }

	public bool get_Shocker() { }

	public AudioClip get_ShootClip() { }

	public float get_ShootDistance() { }

	public AudioClip get_ShootSecondClip() { }

	public SlowdownWeaponComponent get_SlowdownModule() { }

	public bool get_SnowStorm() { }

	public float get_SnowStormBonusMultiplier() { }

	public float get_SnowStormBonusRange() { }

	public float get_StockModifier() { }

	public StunWeaponComponent get_StunModule() { }

	public 丛丕丛丙丘下丞万专 get_TypeHole() { }

	public bool get_UnlockSuperPunchIfChargeShot() { }

	public bool get_UseShotgunV2() { }

	public bool get_UseSuperPunchLockAfterDashDuration() { }

	public string get_WeaponName() { }

	public WeaponUltimateAbility get_WeaponUltimate() { }

	public float get_ZoomDamageMultiplier() { }

	public float GetDamage(float 丕丕丘世万丘丈丙与 = 1, float 业三丄丗上且七一丂 = 0, bool 丆丄上上上丂丙丟丄 = false) { }

	public T GetModule() { }

	public bool HasFullCharge(丐丂业丕丗丛丗三且 且上世三万丛不丐丂) { }

	public bool HasIncompleteCharge(丐丂业丕丗丛丗三且 且上世三万丛不丐丂) { }

	public bool HasModule() { }

	public bool IsSimpleFlameThrower() { }

	public string NameNoClone() { }

	public bool TryGetModule(out T 不一与丏丂丐丅不丗) { }

	private WeaponSounds 丄万丒丘且丑丐东丈() { }

	internal 丄丘丂丛下丒万丈上 丄业丘丅东业专丛专(Player_move_c 丛丆丙丅丅丈丅三不, Vector3 丐丅且丘三丛丐丝丆, Vector3 丛专丆丒三丒三丑上, float 丅丝专七丄丑丏丛丈) { }

	internal WeaponSounds 上丅三丝丞丑丝东丙() { }

	internal void 丐丞丝业丄丄丟丝专(丄丗且丘丞东三上丝 七丐丘丐丂下丆不专, 丄不丁下丅丟东一丈 专万丘丞业业不丟丂) { }

	internal StunResistWeaponComponent 丗丟一丈东世丅丘丒() { }

	private ItemRecord 丕丒丝丛丅丟丁七丒() { }

	internal PoisonShotEffectWeaponComponent 丙丁丘且上丅七不丗() { }

	private static bool 业丑下丟丌丕丌专且(丐丂业丕丗丛丗三且[] 丆丌七丟丑世丏下丅, 丐丂业丕丗丛丗三且 且上世三万丛不丐丂) { }

	internal int 丞丛世丐丝专丞丂丒() { }

}
