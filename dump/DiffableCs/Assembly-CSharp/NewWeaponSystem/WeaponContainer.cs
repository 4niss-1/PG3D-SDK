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
	private List<WeaponComponent> 丆丄业丗三丐上丈丏; //Field offset: 0x78
	[SerializeField]
	private WeaponSounds legacyWeaponSounds; //Field offset: 0x80
	private InstantReloadComponent 丝业丂与丒丌东丈上; //Field offset: 0x88
	public bool isZooming; //Field offset: 0x90
	public 世丆业三下丟一丙丈 TypeDead; //Field offset: 0x94

	public bool 一不七丏丝丛与丟丞
	{
		 get { } //Length: 5
	}

	public AudioClip 一丛丆三丘一丌世七
	{
		 get { } //Length: 35
	}

	internal StunResistWeaponComponent 丁三与万丑丝丄丄丑
	{
		internal get { } //Length: 57
	}

	public AudioClip 丁下且与丐世丘丏下
	{
		 get { } //Length: 35
	}

	public bool 丁下丟丕世丈丏丏丘
	{
		 get { } //Length: 33
	}

	public CharmingWeaponComponent 丂下东丐世一与丕三
	{
		 get { } //Length: 57
	}

	public float 丂不丟丞丄七丝不丛
	{
		 get { } //Length: 35
	}

	public bool 丂与丝丝丌东丏丟世
	{
		 get { } //Length: 33
	}

	public float 丂丐丁与万丈丆一丑
	{
		 get { } //Length: 44
	}

	public bool 丂且丑下丈一丅七与
	{
		 get { } //Length: 33
	}

	public Vector2 丂丕丈上上与不丟且
	{
		 get { } //Length: 35
	}

	public int 丂东三丛丈丕万上专
	{
		 get { } //Length: 32
	}

	public string 七丁丙丒丐不万丗三
	{
		 get { } //Length: 5
	}

	public bool 七丘丛丙丟与东丑东
	{
		 get { } //Length: 33
	}

	public bool 七丛与东且丞一丑丞
	{
		 get { } //Length: 35
	}

	public bool 丄不东丅丟且下丈丑
	{
		 get { } //Length: 33
	}

	public float 丄专丞丁丌丞专与丆
	{
		 get { } //Length: 6
	}

	public float 丄世三丑丁丟专丟丕
	{
		 get { } //Length: 35
	}

	public ItemRecord 丄丝与丞丐丟三丏丟
	{
		 get { } //Length: 35
	}

	public float 丆一业丌丒丏专丁丁
	{
		 get { } //Length: 35
	}

	public bool 丆丄丄丏丂不丏丒七
	{
		 get { } //Length: 33
	}

	public int 丆丒丑丆三丟丛丁丅
	{
		 get { } //Length: 32
	}

	public int 丆专丟丆东丏不七上
	{
		 get { } //Length: 4
	}

	internal int 丆业丄丛上丝丙一丌
	{
		internal get { } //Length: 4
	}

	public GameObject 丆丞丝不丒丌丘三丟
	{
		 get { } //Length: 35
	}

	public int 万丙东与七丏丟丈丄
	{
		 get { } //Length: 32
	}

	public bool 丈丅丕丗不丕三丞与
	{
		 get { } //Length: 44
	}

	internal PoisonShotEffectWeaponComponent 丈丑丁专万七丌丟东
	{
		internal get { } //Length: 57
	}

	public bool 丈丑万三东业东三丒
	{
		 get { } //Length: 25
	}

	private WeaponSounds 丈丗丄三丗不丌丆丁
	{
		private get { } //Length: 153
	}

	public bool 三三东七业丑丘七不
	{
		 get { } //Length: 33
	}

	public bool 上七丞丄丈且丗丌丒
	{
		 get { } //Length: 5
	}

	public bool 上东丒一丌丗丑丛东
	{
		 get { } //Length: 84
	}

	public bool 丌七丗丅丂丙丞丂丈
	{
		 get { } //Length: 35
	}

	public float 丌万丟丄丈专万专一
	{
		 get { } //Length: 34
	}

	public int 不丂东不七丄三业且
	{
		 get { } //Length: 4
	}

	public bool 不与一丌丄丛三丈三
	{
		 get { } //Length: 33
	}

	public bool 不丞下丐一业专丕三
	{
		 get { } //Length: 5
	}

	public bool 与三丌一七七一丅丕
	{
		 get { } //Length: 33
	}

	public bool 与业丅丂丁丛丒丑丆
	{
		 get { } //Length: 33
	}

	public bool 丏丗业业与不丄万上
	{
		 get { } //Length: 33
	}

	public bool 丏丙丏上丏丁世与业
	{
		 get { } //Length: 33
	}

	public bool 丏丞丑下丛丒东七三
	{
		 get { } //Length: 33
	}

	public float 丐七丒世丄万丐与丑
	{
		 get { } //Length: 34
	}

	public SlowdownWeaponComponent 丐丆世上专丅丅丐丁
	{
		 get { } //Length: 57
	}

	public bool 丐三不丛丐丂上七丏
	{
		 get { } //Length: 33
	}

	public WeaponReloadEffect[] 丐且一三东丗丂东丕
	{
		 get { } //Length: 33
	}

	public bool 丐丛丘丕丕丁丞下丘
	{
		 get { } //Length: 33
	}

	public bool 丑丁丏丆丝东且丅上
	{
		 get { } //Length: 35
	}

	public float 丑与与丑世丏世丘业
	{
		 get { } //Length: 34
	}

	public BreakoutWeaponComponent 丑丐专东上丝丙丛丘
	{
		 get { } //Length: 57
	}

	public bool 丑丗且丘丞下东丝丒
	{
		 get { } //Length: 33
	}

	public string 丒七丒丁上丁丏世专
	{
		 get { } //Length: 35
	}

	public bool 丒专三万丞七丛业丗
	{
		 get { } //Length: 33
	}

	public MinigunController 专丘丁万专丒丞丆上
	{
		 get { } //Length: 33
	}

	public int 专业丆丅丛丄丈一一
	{
		 get { } //Length: 29
	}

	private ItemRecord 丗一丙丈丞一丂丅丗
	{
		private get { } //Length: 145
	}

	public bool 丗专丂丛丏丕专专丘
	{
		 get { } //Length: 33
	}

	public float 丗且丘丛丘一业业丂
	{
		 get { } //Length: 6
	}

	public float 且专下万丌丕丕下丁
	{
		 get { } //Length: 2963
	}

	public CurseWeaponComponent 丕丂丂丑世与丕一丐
	{
		 get { } //Length: 57
	}

	public AbsorptionWeaponComponent 丕与专一与丐丏世丅
	{
		 get { } //Length: 57
	}

	public bool 丕丐丒丞丌丌丑丝丅
	{
		 get { } //Length: 33
	}

	public int 丕且业丄丂上丅丑丌
	{
		 get { } //Length: 32
	}

	public bool 世丁丑世下丕丗丟丗
	{
		 get { } //Length: 33
	}

	public bool 世丄万上丟业丕丏丆
	{
		 get { } //Length: 33
	}

	public bool 世丆丝丛丐上东丒不
	{
		 get { } //Length: 33
	}

	public float 世下丏丈丙丕万不丛
	{
		 get { } //Length: 34
	}

	public float 世世专丟丕上丘与丅
	{
		 get { } //Length: 34
	}

	public bool 世东丘丐下且丑一丗
	{
		 get { } //Length: 33
	}

	public WeaponUltimateAbility 世丞丘业东丐丌丘丈
	{
		 get { } //Length: 33
	}

	public 丘下丞丞一一丈丒丟 丘下丞丞一一丈丒丟
	{
		 get { } //Length: 32
	}

	public bool 丙万东万不业丝丂丟
	{
		 get { } //Length: 33
	}

	public AudioClip 丙不上且丞丏丆丞丄
	{
		 get { } //Length: 35
	}

	public StunWeaponComponent 丙丞丟丒业与丕一丈
	{
		 get { } //Length: 57
	}

	public bool 业丕三三丒丝丒世且
	{
		 get { } //Length: 33
	}

	public bool 丛丘世丌丑丘丈东东
	{
		 get { } //Length: 33
	}

	public BlindWeaponComponent 丛丝丅丑万专世丙不
	{
		 get { } //Length: 57
	}

	public bool 东丒东丄世世上丌丙
	{
		 get { } //Length: 33
	}

	public float 东丕丆丑且丟不丂丐
	{
		 get { } //Length: 34
	}

	public bool 丝丂丂丟丂丅丂丐下
	{
		 get { } //Length: 5
	}

	public bool 丝业丈丈业世丕丄丗
	{
		 get { } //Length: 33
	}

	public bool 丞三万上丏丞丄丝一
	{
		 get { } //Length: 33
	}

	public List<BulletSpawnPoint> 丞丑业丄且七丒丛三
	{
		 get { } //Length: 33
	}

	public bool 丞世丂丞丘专丅丐丗
	{
		 get { } //Length: 33
	}

	public bool 丟丂丕丆丁一万丐丆
	{
		 get { } //Length: 106
	}

	public bool 丟丄丟丏丕丕丁上丄
	{
		 get { } //Length: 33
	}

	public bool 丟专丗丟丌丟丁丁丆
	{
		 get { } //Length: 33
	}

	public WeaponContainer() { }

	public void ApplyFeedbackShotImpulse() { }

	private void Awake() { }

	public bool CheckRailgunAvailable(bool 丞世丙丏丛丝丘丅下) { }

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

	public 丘下丞丞一一丈丒丟 get_TypeHole() { }

	public bool get_UnlockSuperPunchIfChargeShot() { }

	public bool get_UseShotgunV2() { }

	public bool get_UseSuperPunchLockAfterDashDuration() { }

	public string get_WeaponName() { }

	public WeaponUltimateAbility get_WeaponUltimate() { }

	public float get_ZoomDamageMultiplier() { }

	public float GetDamage(float 且丟丈丞七三专丁一 = 1, float 丌丛万且丅一不专丕 = 0, bool 且丆丄一丕丙世丛三 = false) { }

	public T GetModule() { }

	public bool HasFullCharge(丏一丈丑专丕丂丛丛 丒七丛下丆丒东世万) { }

	public bool HasIncompleteCharge(丏一丈丑专丕丂丛丛 丒七丛下丆丒东世万) { }

	public bool HasModule() { }

	public bool IsSimpleFlameThrower() { }

	public string NameNoClone() { }

	public bool TryGetModule(out T 丆东丟丁丅丏丞下丄) { }

	internal WeaponSounds 一丟丕丂丕丂三三丟() { }

	private static bool 丂丐下丁下一丞东丘(丏一丈丑专丕丂丛丛[] 丙丆丟丁不丂七丂东, 丏一丈丑专丕丂丛丛 丒七丛下丆丒东世万) { }

	internal 丒丘丝丞丟丑丟专丂 丄上丏丐丒丏丈不不(Player_move_c 业不丈丒丏上丌丏业, Vector3 丕丅丂东上丏上丏三, Vector3 下丅下丘业丞上丆七, float 七上上丗丆专丟丕不) { }

	internal void 丆丏东丈与丅不丟丟(丞丟东丕丞下一丛丘 丂丆丏下丞与世丙万, 丆丌丏上不一丌东丏 丗丛世与专且万丕丁) { }

	internal int 丆丗一万丘与丌丞丈() { }

	private WeaponSounds 丈上丕与丘一世业万() { }

	internal StunResistWeaponComponent 丏丞丙丁丕万丈东丝() { }

	private ItemRecord 专且一丒上丝世一丑() { }

	internal PoisonShotEffectWeaponComponent 丞业东丗上上东丁世() { }

}
