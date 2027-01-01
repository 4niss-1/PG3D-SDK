//Type is in global namespace

public sealed class WeaponSounds : PGBehaviour
{
	public enum 丈七且七丛丕丑丒丕
	{
		Sheep = 0,
		Beetle = 1,
		Mutant = 2,
		Cube = 3,
		AncKnow = 4,
	}

	public enum 丈且丙丄下世丄世七
	{
		ragdoll = 0,
		explosion = 1,
		energyBlue = 2,
		energyRed = 3,
		energyPink = 4,
		energyCyan = 5,
		energyLight = 6,
		energyGreen = 7,
		energyOrange = 8,
		energyWhite = 9,
		like = 10,
		meltBlack = 11,
		stone = 12,
		blackGunk = 13,
		cartoon = 14,
		meltRed = 15,
		meltSouls = 16,
		explodeRed = 17,
		hypno = 18,
		flyingAngel = 19,
		bubbles = 20,
		pixelStorm = 21,
		meltRedSoft = 22,
	}

	public enum 丐丂业丕丗丛丗三且
	{
		HeadMagnifier = 0,
		Polymorpher = 1,
		Dash = 2,
		Harpoon = 3,
	}

	public enum 专丝丗七丏丟丌丁丗
	{
		X = 0,
		Y = 1,
		Z = 2,
	}

	public enum 且与且丌丅专专不丕
	{
		Automatic = 0,
		SingleShot = 1,
		Rockets = 2,
		Mortar = 3,
		Laser = 4,
		Shotgun = 5,
		Chainsaw = 6,
		Flamethrower = 7,
		ElectroThrower = 8,
		WallBreak = 9,
		AreaDamage = 10,
		Zoom = 11,
		ThroughEnemies = 12,
		Detonation = 13,
		GuidedAmmunition = 14,
		Ricochet = 15,
		SeveralMissiles = 16,
		Silent = 17,
		ForSandbox = 18,
		SlowTheTarget = 19,
		SemiAuto = 20,
		ChargingShot = 21,
		StickyMines = 22,
		DamageAbsorbtion = 23,
		ChainShot = 24,
		AutoHoming = 25,
		DamageSphere = 26,
		PoisonShots = 27,
		PoisonMines = 28,
		GravitationForce = 29,
		Healing = 30,
		Flying = 31,
		Radiation = 32,
		DamageReflection = 33,
		Invisibility = 34,
		Resurrection = 35,
		Burning = 36,
		TimeShift = 37,
		LifeSteal = 38,
		Melee = 39,
		GadgetBlocker = 40,
		AreaOfEffects = 41,
		Bleeding = 42,
		CriticalDamage = 43,
		DamageBoost = 44,
		DamageTransfer = 45,
		DisableJump = 46,
		Charm = 47,
		Random = 48,
		Ghost = 49,
		RocketControl = 50,
		SelfExplosion = 51,
		ArmorBonus = 52,
		XRayVision = 53,
		ClusterBomb = 54,
		DoubleJump = 55,
		Minigun = 56,
		TeammateHealing = 57,
		Harpoon = 58,
		Teleportation = 59,
		Spray = 60,
		EnemyDetector = 61,
		Curse = 62,
		PolymorphSheep = 63,
		PolymorphBeetle = 64,
		ReloadingDamage = 65,
		RandomRockets = 66,
		Nothing = 67,
		BurnProtection = 68,
		MarkingEnemies = 69,
		BoostDamageTeammate = 70,
		SequentialExplosions = 71,
		IncreaseHead = 72,
		SuperKick = 73,
		Shield = 74,
		Spurt = 75,
		HealingArea = 76,
		KilledTargetExplode = 77,
		PlayerHologram = 78,
		EnemyKillCancellation = 79,
		TimeDilation = 80,
		Vampirism = 81,
		StreamBeam = 82,
		Boomerang = 83,
		SeriesHits = 84,
		CoinDropChance = 85,
		Weakening = 86,
		Blind = 87,
		PlasmaRocket = 88,
		AmmoRestore = 89,
		WaterCannon = 90,
		InvisibilityReloading = 91,
		Barrier = 92,
		UnlimitedAmmo = 93,
		NoSelfDamage = 94,
		BonusPointsOnRevenge = 95,
		ShieldsPenetration = 96,
		ReloadingBlocksGadget = 97,
		ThermalVision = 98,
		TeleportationShoot = 99,
		ShieldReloading = 100,
		BonusPointsForKill = 101,
		BonusPointsForAssisits = 102,
		AmmoSteal = 103,
		SuperBurning = 104,
		InvisibilityAfterKill = 105,
		SuperRocketJump = 106,
		PolymorphMutant = 107,
		TargetFreeze = 108,
		ReloadingHealing = 109,
		SpurtIfFullCharged = 110,
		ReloadingHealingTeammate = 111,
		DamageBoostAfterKill = 112,
		ShotgunLaser = 113,
		ReloadingHologram = 114,
		ElectroShock = 115,
		FastAfterKill = 116,
		ClusterMine = 117,
		HarpoonIfFullCharged = 118,
		IncreaseHeadDamage = 119,
		InvisibilityAfterRespawn = 120,
		ReloadingArmorRestore = 121,
		GemDropChance = 122,
		PoisonProtection = 123,
		ReducedHeadDamage = 124,
		LifeAndArmorSteal = 125,
		BleedingProtection = 126,
		DotgProtection = 127,
		ReloadingHealAndArmorRestore = 128,
		ReloadingFirstCrit = 129,
		ReloadingBazooka = 130,
		AmmoRestoreTeammate = 131,
		Stun = 132,
		PolymorphError = 133,
		ReloadinGravitationForce = 134,
		SuperPoison = 135,
		PolymorphAlien = 136,
		StatTrack = 137,
		ArmorRegen = 138,
		HealingAndArmorRegen = 139,
		Marathon = 140,
		ChargeSlow = 141,
		Berserk = 142,
		Backstab = 143,
		BarrierAgression = 144,
		CleanseOnReload = 145,
		StickyAim = 146,
		PierceGrenade = 147,
		InstantReload = 148,
		DamageBoostAfterHeadshot = 149,
		TeammateShield = 150,
		CheatDeath = 151,
		ShieldArea = 152,
		OpticalChainDamage = 153,
		Cool = 154,
		AreaGadgetBlock = 155,
		StunResist = 156,
		None = 99999,
	}

	public enum 丙丂不丐与三丘丞专
	{
		Railgun = 0,
	}

	public enum 丛丕丛丙丘下丞万专
	{
		None = -1,
		Standart = 0,
	}

	public enum 丝一且丞万丐丟丄丄
	{
		None = -1,
		PlayerShield = 0,
	}

	public enum 丝七丄且丛丛业且丄
	{
		none = -1,
		standart = 0,
		red = 1,
		for252 = 2,
		turquoise = 3,
		green = 4,
		violet = 5,
		pistol = 6,
		shotgun = 7,
		minigun = 8,
		snipe = 9,
		blue = 10,
		orange = 11,
		sniperViolet = 12,
		shotgunLonger = 13,
		sniperBlue = 14,
		voltage = 15,
		redSolid = 16,
		violetSolid = 17,
		redSolidSlim = 18,
	}

	internal const string 丘丁丑丂丒上丂七丏; //Field offset: 0x0
	private const float 丟世丒丒三丛丄万三; //Field offset: 0x0
	private const float 丏丏万丁丘万下世丅; //Field offset: 0x0
	internal static Dictionary<int, int> 七三世上丗丄丐丆丅; //Field offset: 0x0
	internal static readonly string 不丁丙东与丗丏丞丌; //Field offset: 0x8
	internal static readonly string 丈丅丝东世丒七不丕; //Field offset: 0x10
	internal static readonly string 丞不丁丗丝东且不丆; //Field offset: 0x18
	internal static readonly string 丆且丞丗丙丗丅与业; //Field offset: 0x20
	internal static readonly string 专丙丛三专东丛丆丂; //Field offset: 0x28
	internal static readonly string 下丌丘丆一丄丘东丌; //Field offset: 0x30
	internal static readonly string 三丗三三丏下一东丁; //Field offset: 0x38
	internal static readonly string 丛丌丟丁业世丑丑上; //Field offset: 0x40
	internal static readonly string 三上丑丘丙七丈丗下; //Field offset: 0x48
	internal static readonly string 丞丁丂丌万丗丘丒万; //Field offset: 0x50
	internal static readonly string 丌七不与丘丆丕丛三; //Field offset: 0x58
	internal static readonly string 丄东一七七且丏世丟; //Field offset: 0x60
	internal static readonly string 一万丁且七丁上丐丆; //Field offset: 0x68
	internal static readonly string 丘东丞且三丄丙下一; //Field offset: 0x70
	internal static readonly string 丅万与下丈上七专丂; //Field offset: 0x78
	internal static readonly string 东一万丙丝丑丏世万; //Field offset: 0x80
	internal static readonly string 丟丐业专丏七丟七丆; //Field offset: 0x88
	private static string[] 且丑丅丘万专业丙丟; //Field offset: 0x90
	public static string[] alternativeNames; //Field offset: 0x98
	internal static Vector2 丑东专丌丝丗且丝下; //Field offset: 0xA0
	internal static float 丅丄丅丒不丙丐万丝; //Field offset: 0xA8
	internal static bool 丑丛丄丈三不丕丞丂; //Field offset: 0xAC
	internal static bool 与丅丘七丗七万丗丆; //Field offset: 0xAD
	internal static bool 丕丁世专丏万丛丞丄; //Field offset: 0xAE
	internal static bool 丘丘不丏业丛丝下丝; //Field offset: 0xAF
	[CompilerGenerated]
	private bool <丒丄东丙丆与丙丂丄>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private bool <七不且专丟丝丒丒丏>k__BackingField; //Field offset: 0x51
	[CompilerGenerated]
	private bool <下丝丐三丟上丁丁与>k__BackingField; //Field offset: 0x52
	[CompilerGenerated]
	private bool <丛一七丂丞丒三万万>k__BackingField; //Field offset: 0x53
	[CompilerGenerated]
	private bool <东丑专与丆专丁丒丂>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private bool <下丛专丏丑三业丛丈>k__BackingField; //Field offset: 0x55
	[CompilerGenerated]
	private bool <东丏下丑不丁丛且且>k__BackingField; //Field offset: 0x56
	[CompilerGenerated]
	private bool <万丟丂业七丗丂世万>k__BackingField; //Field offset: 0x57
	private 不丆丙丁丕丆丒丝丟 专丏丆丂丄专丈丟丙; //Field offset: 0x58
	[Tooltip("Место нахождение оружия в нижнем баре игрока (раскладке)")]
	[丛不丁丛丁专东上丕("Common")]
	public int categoryNabor; //Field offset: 0x60
	public int[] filterMap; //Field offset: 0x68
	public 丈且丙丄下世丄世七 typeDead; //Field offset: 0x70
	public int ammoInClip; //Field offset: 0x74
	public int InitialAmmo; //Field offset: 0x78
	public int maxAmmo; //Field offset: 0x7C
	public int ammoForBonusShotMelee; //Field offset: 0x80
	public int ammoFromBonus; //Field offset: 0x84
	public string localizeWeaponKey; //Field offset: 0x88
	public CustomInvisMaterialConfig[] CustomInvisShaderConfigs; //Field offset: 0x90
	[丂不丆丆东业丕不丑]
	public string alternativeName; //Field offset: 0x98
	[丛不丁丛丁专东上丕("EventAndClan")]
	public bool IsEvent; //Field offset: 0xA0
	public bool IsCraftFromSet; //Field offset: 0xA1
	public bool IsCraft; //Field offset: 0xA2
	[丂不丆丆东业丕不丑]
	public bool IsClansCraft; //Field offset: 0xA3
	[丛不丁丛丁专东上丕("Scatter")]
	public float tekKoof; //Field offset: 0xA4
	public float upKoofFire; //Field offset: 0xA8
	public float downKoofFirst; //Field offset: 0xAC
	public float downKoof; //Field offset: 0xB0
	internal float 丘丈丝丙专丆东三丏; //Field offset: 0xB4
	[SerializeField]
	private float timerForTekKoofVisual; //Field offset: 0xB8
	[SerializeField]
	private float timerForTekKoofVisualByFireRate; //Field offset: 0xBC
	public float timeForTekKoofVisual; //Field offset: 0xC0
	[SerializeField]
	private bool firstShotScatter; //Field offset: 0xC4
	internal float 丝丁业丁万七世世丐; //Field offset: 0xC8
	[SerializeField]
	private float moveScatterCoeff; //Field offset: 0xCC
	[SerializeField]
	private bool instantHorizontalMoveScatterCoeff; //Field offset: 0xD0
	[SerializeField]
	private bool instantVerticalMoveScatterCoeff; //Field offset: 0xD1
	[SerializeField]
	private bool scatterInversion; //Field offset: 0xD2
	[SerializeField]
	[丂不丆丆东业丕不丑]
	private bool enableRocketScatter; //Field offset: 0xD3
	[Tooltip("Есть ли у этого оружия зум (прицел)")]
	[丛不丁丛丁专东上丕("Zoom")]
	public bool isZooming; //Field offset: 0xD4
	public bool zoomXray; //Field offset: 0xD5
	[SerializeField]
	internal 丝丝丁丕丁丗丌东且 xRayType; //Field offset: 0xD8
	public GameObject iRayEffect; //Field offset: 0xE0
	[SerializeField]
	private float fieldOfViewZomm; //Field offset: 0xE8
	public bool considerScopeValues; //Field offset: 0xEC
	public float scopeCircleRadius; //Field offset: 0xF0
	public float scopePointsSpeed; //Field offset: 0xF4
	public float scopeMovementSpeed; //Field offset: 0xF8
	public float scopeTrashHoldForDistanceToPoint; //Field offset: 0xFC
	public float scopeStartValueSpeedIncreace; //Field offset: 0x100
	public float scopeIncreaceStep; //Field offset: 0x104
	public bool useZoomSensitivityMultiplierOverride; //Field offset: 0x108
	[Range(0.01, 2)]
	[丂不丆丆东业丕不丑]
	public float zoomSensitivityMultiplierOverride; //Field offset: 0x10C
	[FormerlySerializedAs("startZone")]
	[丛不丁丛丁专东上丕("ZoomScatter")]
	public Vector2 startZoneZoom; //Field offset: 0x110
	[FormerlySerializedAs("maxKoof")]
	public float maxKoofZoom; //Field offset: 0x118
	[FormerlySerializedAs("upKoofFire")]
	public float upKoofFireZoom; //Field offset: 0x11C
	[FormerlySerializedAs("downKoofFirst")]
	public float downKoofFirstZoom; //Field offset: 0x120
	[FormerlySerializedAs("downKoof")]
	public float downKoofZoom; //Field offset: 0x124
	internal float 一业丁东丛丈一丛丂; //Field offset: 0x128
	[SerializeField]
	private bool firstShotScatterZoom; //Field offset: 0x12C
	[SerializeField]
	private float moveScatterCoeffZoom; //Field offset: 0x130
	[SerializeField]
	private bool instantHorizontalMoveScatterCoeffZoom; //Field offset: 0x134
	[SerializeField]
	private bool instantVerticalMoveScatterCoeffZoom; //Field offset: 0x135
	[SerializeField]
	private bool scatterInversionZoom; //Field offset: 0x136
	[SerializeField]
	[丂不丆丆东业丕不丑]
	public float recoilCoeffZoom; //Field offset: 0x138
	[丛不丁丛丁专东上丕("Shields Penetration")]
	public bool ignoreBarrier; //Field offset: 0x13C
	public bool ignoreSlyWolf; //Field offset: 0x13D
	public bool ignoreReflector; //Field offset: 0x13E
	[Tooltip("Для всех видов оружия - совмещает три настройки выше и показывает эффект")]
	public bool IsBarrierAgression; //Field offset: 0x13F
	[SerializeField]
	[丂不丆丆东业丕不丑]
	internal string BarrierAgressionVFX; //Field offset: 0x140
	[丛不丁丛丁专东上丕("Bazooka")]
	public bool bazooka; //Field offset: 0x148
	public bool raycastOnRocketFire; //Field offset: 0x149
	[SerializeField]
	private bool isMomentumProjectile; //Field offset: 0x14A
	public float bazookaDelay; //Field offset: 0x14C
	public int rocketNum; //Field offset: 0x150
	public float stepTimeInSeriaBazooka; //Field offset: 0x154
	public string bazookaExplosionName; //Field offset: 0x158
	public float bazookaExplosionRadius; //Field offset: 0x160
	public float bazookaExplosionRadiusSelf; //Field offset: 0x164
	public float bazookaImpulseRadius; //Field offset: 0x168
	public bool bazookaUseGunFlashDirection; //Field offset: 0x16C
	public bool isLightning; //Field offset: 0x16D
	public bool isGhost; //Field offset: 0x16E
	public bool isGhostAdaptive; //Field offset: 0x16F
	public bool grenadeLauncher; //Field offset: 0x170
	public int countInSeriaBazooka; //Field offset: 0x174
	public bool useAmmoForEachRocketInSeriaBazooka; //Field offset: 0x178
	public float impulseForce; //Field offset: 0x17C
	public float impulseForceSelf; //Field offset: 0x180
	public bool isDifferentffectsInSeria; //Field offset: 0x184
	public bool fanRocketShoot; //Field offset: 0x185
	public float fangAngle; //Field offset: 0x188
	public int[] bazookaRandomRockets; //Field offset: 0x190
	[丂不丆丆东业丕不丑]
	public bool bazookaUltimateShoot; //Field offset: 0x198
	[丛不丁丛丁专东上丕("Melee")]
	public bool isMelee; //Field offset: 0x199
	public bool isMeleeSlasher; //Field offset: 0x19A
	public bool isSlasherCheckToWall; //Field offset: 0x19B
	public bool isMeleeGravitationForce; //Field offset: 0x19C
	public float meleeGravitationForceStrength; //Field offset: 0x1A0
	public float meleeGravitationForceDuration; //Field offset: 0x1A4
	public float radiusRoundMelee; //Field offset: 0x1A8
	[Tooltip("Сейчас работает только с 1900 и 1819 пушкой")]
	public float meleeWallThicknessThreshold; //Field offset: 0x1AC
	public float meleeAttackTimeModifier; //Field offset: 0x1B0
	public bool gradualExplosions; //Field offset: 0x1B4
	public bool isRoundMelee; //Field offset: 0x1B5
	public bool isPiercingMelee; //Field offset: 0x1B6
	public float distancePiercingMelee; //Field offset: 0x1B8
	public bool useAngleForRoundMelee; //Field offset: 0x1BC
	public int meleePunchesCount; //Field offset: 0x1C0
	public bool IsBackstab; //Field offset: 0x1C4
	[丂不丆丆东业丕不丑]
	public float BackstabMultiplier; //Field offset: 0x1C8
	[丛不丁丛丁专东上丕("Bullet")]
	public int countShots; //Field offset: 0x1CC
	public 丝七丄且丛丛业且丄 typeTracer; //Field offset: 0x1D0
	public bool bulletBreakout; //Field offset: 0x1D4
	public bool bulletExplode; //Field offset: 0x1D5
	public bool isShotGun; //Field offset: 0x1D6
	public bool bulletSuperBreakout; //Field offset: 0x1D7
	public 丛丕丛丙丘下丞万专 typeHole; //Field offset: 0x1D8
	public float bulletDelay; //Field offset: 0x1DC
	public bool bulletDelayHideTracer; //Field offset: 0x1E0
	[丂不丆丆东业丕不丑]
	public float shootDelay; //Field offset: 0x1E4
	[丛不丁丛丁专东上丕("Railgun")]
	public bool freezer; //Field offset: 0x1E8
	public int countReflectionRay; //Field offset: 0x1EC
	public bool railgun; //Field offset: 0x1F0
	public string railName; //Field offset: 0x1F8
	public bool railgunStopAtWall; //Field offset: 0x200
	[丂不丆丆东业丕不丑]
	public bool useSpawnPointRotationOnFreezer; //Field offset: 0x201
	[丛不丁丛丁专东上丕("Charge")]
	public float superPunchLockAfterDashDuration; //Field offset: 0x204
	public bool useSuperPunchLockAfterDashDuration; //Field offset: 0x208
	public bool unlockSuperPunchIfChargeShot; //Field offset: 0x209
	public bool isCharging; //Field offset: 0x20A
	public bool useOneAmmoOnCHarge; //Field offset: 0x20B
	public bool isChargeOrbital; //Field offset: 0x20C
	public GameObject chargeEffect; //Field offset: 0x210
	public bool chargeLoop; //Field offset: 0x218
	public bool crossfadeChargeAnim; //Field offset: 0x219
	public float crossfadeSpeed; //Field offset: 0x21C
	public int chargeMax; //Field offset: 0x220
	public float chargeTime; //Field offset: 0x224
	public bool invisWhenCharged; //Field offset: 0x228
	public bool IsSlowdownCharge; //Field offset: 0x229
	public float SlowdownChargeCoeff; //Field offset: 0x22C
	public float SlowdownChargeTime; //Field offset: 0x230
	[Range(0.1, 1)]
	[Tooltip("Во сколько раз сужается прицел при полном заряде. 1 = без изменений.")]
	public float chargeCrosshairCoef; //Field offset: 0x234
	[Tooltip("Включает VFX вспышки прицела в момент завершения зарядки для этого оружия.")]
	public bool useChargeCompleteCrosshairVfx; //Field offset: 0x238
	[Tooltip("Включает VFX свечения прицела, пока оружие полностью заряжено, для этого оружия.")]
	public bool useChargedCrosshairVfx; //Field offset: 0x239
	[丂不丆丆东业丕不丑]
	public float SlowdownChargeRadius; //Field offset: 0x23C
	[丛不丁丛丁专东上丕("Effects")]
	public bool isDamageHeal; //Field offset: 0x240
	public bool isDamageAndArmorHeal; //Field offset: 0x241
	public float damageHealMultiplier; //Field offset: 0x244
	public bool isGadgetDisabler; //Field offset: 0x248
	public float gadgetDisableTime; //Field offset: 0x24C
	public bool isPoisoning; //Field offset: 0x250
	[SerializeField]
	private int poisonCount; //Field offset: 0x254
	public float poisonDamageMultiplier; //Field offset: 0x258
	[SerializeField]
	private float poisonTime; //Field offset: 0x25C
	[SerializeField]
	internal 且丝世丝丑丄下东丑 poisonType; //Field offset: 0x260
	[SerializeField]
	internal string customEffectName; //Field offset: 0x268
	[SerializeField]
	internal bool isIgnoreIgnoreDamage; //Field offset: 0x270
	public bool healer; //Field offset: 0x271
	public bool jumpDisabler; //Field offset: 0x272
	public float jumpDisableTime; //Field offset: 0x274
	public bool isCursing; //Field offset: 0x278
	public float curseTime; //Field offset: 0x27C
	public float curseDamageMultiplier; //Field offset: 0x280
	public int curseMarkId; //Field offset: 0x284
	public bool isSlowdown; //Field offset: 0x288
	[Range(0.01, 10)]
	public float slowdownCoeff; //Field offset: 0x28C
	public float slowdownTime; //Field offset: 0x290
	public bool isSlowdownStack; //Field offset: 0x294
	public int maxStack; //Field offset: 0x298
	public bool isStun; //Field offset: 0x29C
	public float stunCoeff; //Field offset: 0x2A0
	public float stunTime; //Field offset: 0x2A4
	public float stunRadius; //Field offset: 0x2A8
	public bool isStunResist; //Field offset: 0x2AC
	public int stunResistCoef; //Field offset: 0x2B0
	public bool fireImmunity; //Field offset: 0x2B4
	public bool bleedingImmunity; //Field offset: 0x2B5
	public bool toxicImmunity; //Field offset: 0x2B6
	[Range(0, 1)]
	[Tooltip("SoundFXVolume percent volume")]
	public float percentHitSoundsVolume; //Field offset: 0x2B8
	[Header("Enemy Marker Effect")]
	public bool enemyMarker; //Field offset: 0x2BC
	public bool enemyMarkerWhenAiming; //Field offset: 0x2BD
	public bool enemyMarkerWhenShot; //Field offset: 0x2BE
	public float enemyMarketChargeTime; //Field offset: 0x2C0
	public float enemyMarkerAngle; //Field offset: 0x2C4
	public float enemyMarkerTriangleCathetLength; //Field offset: 0x2C8
	public int enemyMarkId; //Field offset: 0x2CC
	[Header("Head Magnifier Effect")]
	public bool isHeadMagnifier; //Field offset: 0x2D0
	public float headMagnifierTime; //Field offset: 0x2D4
	[Header("Blind Effect")]
	public bool isBlindEffect; //Field offset: 0x2D8
	[SerializeField]
	internal 丆丏丙与业上专与丒 blindEffect; //Field offset: 0x2DC
	public float isBlindEffectTime; //Field offset: 0x2E0
	[Header("Heal Effect")]
	public bool isCustomHealEffect; //Field offset: 0x2E4
	[SerializeField]
	internal 丆丏丙与业上专与丒 customHealEffect; //Field offset: 0x2E8
	[Header("Charm Effect")]
	public bool isCharm; //Field offset: 0x2EC
	public float charmTime; //Field offset: 0x2F0
	public float charmMultiplier; //Field offset: 0x2F4
	[Header("Weakness Effect")]
	public bool isWeaknessEffect; //Field offset: 0x2F8
	public float weaknessEffectTime; //Field offset: 0x2FC
	public float weaknessMultiplier; //Field offset: 0x300
	[Header("Increased Headshot damage")]
	public bool isHeadshotDamageIncreased; //Field offset: 0x304
	public float increasedHeadshotDamageMultiplier; //Field offset: 0x308
	[Header("Reduced Headshot damage")]
	public bool isReducedHeadshotDamage; //Field offset: 0x30C
	public float reducedHeadshotDamageMultiplier; //Field offset: 0x310
	[Header("Berserk")]
	public bool IsBerserk; //Field offset: 0x314
	public float BerserkMultiplier; //Field offset: 0x318
	[Header("Boost Damage In Speed")]
	public bool IsBoostDamageInSpeed; //Field offset: 0x31C
	public float BoostDamageInSpeedMultiplier; //Field offset: 0x320
	public float MinSpeed; //Field offset: 0x324
	public float MaxSpeed; //Field offset: 0x328
	[Header("Instant reload")]
	public bool IsInstantReload; //Field offset: 0x32C
	[SerializeField]
	[丂不丆丆东业丕不丑]
	private int _numShotsForInstantReload; //Field offset: 0x330
	[丛不丁丛丁专东上丕("DamageBoostBuff")]
	public bool teammateDamageBoostBuff; //Field offset: 0x334
	public float teammateDamageBoostRadius; //Field offset: 0x338
	public float teammateDamageBoostMultiplier; //Field offset: 0x33C
	public float teammateDamageBoostZoneTime; //Field offset: 0x340
	[丂不丆丆东业丕不丑]
	public float teammateDamageBoostBuffTime; //Field offset: 0x344
	[丛不丁丛丁专东上丕("Dash")]
	public bool isDash; //Field offset: 0x348
	public float dashMaxImpulse; //Field offset: 0x34C
	public float dashDecaySpeed; //Field offset: 0x350
	[丂不丆丆东业丕不丑]
	public float dashDeltaImpact; //Field offset: 0x354
	[丛不丁丛丁专东上丕("Harpoon")]
	public bool harpoon; //Field offset: 0x358
	public Transform harpoonStartPoint; //Field offset: 0x360
	public float harpoonImpulse; //Field offset: 0x368
	public float harpoonDeltaUp; //Field offset: 0x36C
	public float harpooneMaxImpulse; //Field offset: 0x370
	public float harpooneMinImpulse; //Field offset: 0x374
	public float harpoonDecaySpeed; //Field offset: 0x378
	public float harpoonMaxDelta; //Field offset: 0x37C
	public float harpoonMaxDistance; //Field offset: 0x380
	public float harpoonDeltaImpact; //Field offset: 0x384
	[丂不丆丆东业丕不丑]
	public float harpoonMinDistance; //Field offset: 0x388
	[丛不丁丛丁专东上丕("Polymorph")]
	public bool polymorpher; //Field offset: 0x38C
	public float polymorphDuarationTime; //Field offset: 0x390
	public 丈七且七丛丕丑丒丕 polymorphType; //Field offset: 0x394
	[丂不丆丆东业丕不丑]
	public float polymorphMaxHealth; //Field offset: 0x398
	[丛不丁丛丁专东上丕("Snow Storm")]
	public bool snowStorm; //Field offset: 0x39C
	public float snowStormBonusMultiplier; //Field offset: 0x3A0
	public float snowStormBonusRange; //Field offset: 0x3A4
	[Tooltip("true = сфера (360°), false = конус")]
	public bool snowStormSphericalAOE; //Field offset: 0x3A8
	[Tooltip("Полуугол конуса. 0 = MeleeAngle. Только для конуса")]
	public float snowStormConeAngle; //Field offset: 0x3AC
	[Tooltip("Бьёт сквозь стены (без проверки видимости)")]
	public bool snowStormPenetratesWalls; //Field offset: 0x3B0
	[Tooltip("Время притягивания (0 = отключить)")]
	[丂不丆丆东业丕不丑]
	public float snowStormAttractDuration; //Field offset: 0x3B4
	[丛不丁丛丁专东上丕("Armory preview")]
	public string armoryPreviewName; //Field offset: 0x3B8
	[丂不丆丆东业丕不丑]
	public bool useTextureSkinForArmoryPreview; //Field offset: 0x3C0
	[丛不丁丛丁专东上丕("Damage Reflection")]
	public bool isDamageReflection; //Field offset: 0x3C1
	public bool isDamageAbsorption; //Field offset: 0x3C2
	[Range(0, 1)]
	[丂不丆丆东业丕不丑]
	public float damageReflectionValue; //Field offset: 0x3C4
	[丂不丆丆东业丕不丑]
	[丛不丁丛丁专东上丕("Can affect allies")]
	public bool canAffectAllies; //Field offset: 0x3C8
	[丛不丁丛丁专东上丕("Shield Put Buff")]
	public bool isShielder; //Field offset: 0x3C9
	public int shieldPrefabID; //Field offset: 0x3CC
	public 丐丄丈丈丌七丛丗丌 shieldEffectType; //Field offset: 0x3D0
	public float shieldPutValue; //Field offset: 0x3D4
	[丂不丆丆东业丕不丑]
	public float shieldDuration; //Field offset: 0x3D8
	[丛不丁丛丁专东上丕("Killed target explode")]
	public bool isKilledTargetExplode; //Field offset: 0x3DC
	public float killedTargetExplosionRadiusDamage; //Field offset: 0x3E0
	public float killedTargetExplosionRadiusDamageSelf; //Field offset: 0x3E4
	public float killedTargetExplosionDamageMultiplier; //Field offset: 0x3E8
	[丂不丆丆东业丕不丑]
	public string explosionNameForKilledTarget; //Field offset: 0x3F0
	[丛不丁丛丁专东上丕("Coin Drop")]
	public bool isCoinDrop; //Field offset: 0x3F8
	[丂不丆丆东业丕不丑]
	public float coinDropChance; //Field offset: 0x3FC
	[丛不丁丛丁专东上丕("Ammo Restore")]
	public bool ammoRestoreShootTemplate; //Field offset: 0x400
	[Range(0, 1)]
	public float ammoRestorePercent; //Field offset: 0x404
	public bool isAmmoRestore; //Field offset: 0x408
	public int ammoRestoreNumber; //Field offset: 0x40C
	[丂不丆丆东业丕不丑]
	public float ammoRestoreTime; //Field offset: 0x410
	[丛不丁丛丁专东上丕("Flamethrower")]
	public bool flamethrower; //Field offset: 0x414
	public bool isSimpleFlamethrower; //Field offset: 0x415
	internal float 丝上丁丁丗丈丟东丛; //Field offset: 0x418
	public bool dotFlamethrower; //Field offset: 0x41C
	public float dotTimeFlamethrower; //Field offset: 0x420
	public bool dotFlameTimeIsDependedOnChargeTime; //Field offset: 0x424
	public bool dotFlameDamageIsDependedOnChargeTime; //Field offset: 0x425
	public GameObject flamethrowerHitParticleExample; //Field offset: 0x428
	public bool throughEnemiesFlamethrower; //Field offset: 0x430
	public bool IsFlamethrowerLightning; //Field offset: 0x431
	public float FlamethrowerLightningRadius; //Field offset: 0x434
	public uint CountJumpFlamethrowerLightning; //Field offset: 0x438
	public float[] FlamethrowerLightningDamageMultipliers; //Field offset: 0x440
	[丂不丆丆东业丕不丑]
	public float FlamethrowerLightningJumpInterval; //Field offset: 0x448
	[丛不丁丛丁专东上丕("Frost Sword")]
	public bool isFrostSword; //Field offset: 0x44C
	public float frostDamageMultiplier; //Field offset: 0x450
	public float frostRadius; //Field offset: 0x454
	public bool isFrostSwordUseAngle; //Field offset: 0x458
	public float frostSwordAngle; //Field offset: 0x45C
	[丂不丆丆东业丕不丑]
	public float frostSwordnTime; //Field offset: 0x460
	[丛不丁丛丁专东上丕("Invisible")]
	public bool isInvisibleReload; //Field offset: 0x464
	public bool isInvisibleAfterKill; //Field offset: 0x465
	public float invisibleAfterKillTime; //Field offset: 0x468
	public bool firstKillCritical; //Field offset: 0x46C
	public bool isInvisibleAfterRespawn; //Field offset: 0x46D
	public float invisibleAfterRespawnTime; //Field offset: 0x470
	[SerializeField]
	[丂不丆丆东业丕不丑]
	internal 丙丛丏七一丟且丘丙 invisibleParticlesType; //Field offset: 0x474
	[丛不丁丛丁专东上丕("Buff Points")]
	public bool isBuffPoints; //Field offset: 0x478
	public float buffPointsRevenge; //Field offset: 0x47C
	public bool buffPointsRevengeDesigner; //Field offset: 0x480
	public float buffBonusPointsForKill; //Field offset: 0x484
	public bool buffPointsKillDesigner; //Field offset: 0x488
	public float buffBonusPointsForAssist; //Field offset: 0x48C
	public bool buffPointsAssistDesigner; //Field offset: 0x490
	[丂不丆丆东业丕不丑]
	public float buffPointsOther; //Field offset: 0x494
	[丛不丁丛丁专东上丕("ShotgunV2")]
	public float shotgunMinDamageCoef; //Field offset: 0x498
	public float shotgunOverDamageDistance; //Field offset: 0x49C
	[丂不丆丆东业丕不丑]
	public float shotgunOverDamageCoef; //Field offset: 0x4A0
	[丛不丁丛丁专东上丕("Sectors AOE")]
	public bool isSectorsAOE; //Field offset: 0x4A4
	public float sectorsAOEAngleFront; //Field offset: 0x4A8
	public float sectorsAOEAngleBack; //Field offset: 0x4AC
	public float sectorsAOEDamageMultiplierFront; //Field offset: 0x4B0
	public float sectorsAOEDamageMultiplierSide; //Field offset: 0x4B4
	public float sectorsAOEDamageMultiplierBack; //Field offset: 0x4B8
	[丂不丆丆东业丕不丑]
	public float sectorsAOERadiusSectorsAoE; //Field offset: 0x4BC
	[丛不丁丛丁专东上丕("Portal gun")]
	public bool portalGun; //Field offset: 0x4C0
	public bool isPortalExplosion; //Field offset: 0x4C1
	[SerializeField]
	[Tooltip("если тру, то не используем градиент портала, а используем цвет из префаба портала")]
	internal bool _notUsePortalGunGradient; //Field offset: 0x4C2
	public Gradient portalGunGradient; //Field offset: 0x4C8
	[SerializeField]
	[丂不丆丆东业丕不丑]
	internal 丆上丗下丘丙专丗七 portalType; //Field offset: 0x4D0
	[丛不丁丛丁专东上丕("Armor regeneration")]
	public bool isArmorRegeneration; //Field offset: 0x4D4
	public float armorRegenerationPercent; //Field offset: 0x4D8
	[丂不丆丆东业丕不丑]
	public float armorRegenerationTime; //Field offset: 0x4DC
	[丛不丁丛丁专东上丕("Ammo Steal")]
	public bool isAmmoSteal; //Field offset: 0x4E0
	[丂不丆丆东业丕不丑]
	public float ammoStealPercent; //Field offset: 0x4E4
	[丛不丁丛丁专东上丕("IsZoom")]
	public float zoomDamageMultiplier; //Field offset: 0x4E8
	public float shootDistanceIfZoom; //Field offset: 0x4EC
	[丂不丆丆东业丕不丑]
	public 丙丂不丐与三丘丞专[] ifIsZoom; //Field offset: 0x4F0
	[丛不丁丛丁专东上丕("IsFullCharged")]
	public 丐丂业丕丗丛丗三且[] ifIncompleteCharged; //Field offset: 0x4F8
	[丂不丆丆东业丕不丑]
	public 丐丂业丕丗丛丗三且[] ifFullCharged; //Field offset: 0x500
	[丛不丁丛丁专东上丕("Increased Damage From Kill")]
	public bool isIncreasedDamageFromKill; //Field offset: 0x508
	public float damageMultiplier; //Field offset: 0x50C
	[丂不丆丆东业丕不丑]
	public int maxStackIncreasedDamage; //Field offset: 0x510
	[丛不丁丛丁专东上丕("Increased Damage From Headshot")]
	public bool isIncreasedDamageFromHeadShot; //Field offset: 0x514
	public float damageMultiplierAfterHeadshot; //Field offset: 0x518
	[丂不丆丆东业丕不丑]
	public int maxStackIncreasedDamageAfterHeadshot; //Field offset: 0x51C
	[丛不丁丛丁专东上丕("ElectricShock")]
	public bool isElectricShock; //Field offset: 0x520
	[Range(0, 1)]
	public float electricShockCoeff; //Field offset: 0x524
	[丂不丆丆东业丕不丑]
	public float electricShockTime; //Field offset: 0x528
	[丛不丁丛丁专东上丕("Fast After Kill")]
	public bool isFastAfterKill; //Field offset: 0x52C
	public float fastMultiplier; //Field offset: 0x530
	public int maxStackAfterKill; //Field offset: 0x534
	[丂不丆丆东业丕不丑]
	public float timeFastAfterKill; //Field offset: 0x538
	[丛不丁丛丁专东上丕("Critical Setting")]
	public bool isCriticalHitAfterReload; //Field offset: 0x53C
	public float criticalHitAfterReloadChance; //Field offset: 0x540
	[丂不丆丆东业丕不丑]
	public float criticalHitAfterReloadCoef; //Field offset: 0x544
	[丛不丁丛丁专东上丕("Overlay Setting")]
	public GameObject overlayHatEndMask; //Field offset: 0x548
	[丂不丆丆东业丕不丑]
	public GameObject cameraSfxPrefab; //Field offset: 0x550
	[丛不丁丛丁专东上丕("Optical Damage")]
	public bool isOpticalDamage; //Field offset: 0x558
	[丂不丆丆东业丕不丑]
	public bool isOpticalChainDamage; //Field offset: 0x559
	[丛不丁丛丁专东上丕("GadgetBlockerArea")]
	public bool isGadgetBlockerArea; //Field offset: 0x55A
	public float areaGadgetBlockRadius; //Field offset: 0x55C
	public float areaGadgetBlockTickIntervalDelay; //Field offset: 0x560
	public float areaGadgetBlockEffectDuration; //Field offset: 0x564
	[丂不丆丆东业丕不丑]
	public bool areaGadgetBlockCheckWall; //Field offset: 0x568
	[丛不丁丛丁专东上丕("Other")]
	public bool loseFlagWhenShoot; //Field offset: 0x569
	public bool isUnlimitedAmmo; //Field offset: 0x56A
	public bool hideLastBulletsUI; //Field offset: 0x56B
	public bool isShotMelee; //Field offset: 0x56C
	public bool isLeftArmForThrowGrenade; //Field offset: 0x56D
	public float DelayTimer; //Field offset: 0x570
	public bool isMeleeShotAndReloaded; //Field offset: 0x574
	public bool isSpleef; //Field offset: 0x575
	public bool seriesShoot; //Field offset: 0x576
	public bool isBurstShooting; //Field offset: 0x577
	public bool isDamageFromDamageCollider; //Field offset: 0x578
	public bool isDaterWeapon; //Field offset: 0x579
	public bool isDoubleShot; //Field offset: 0x57A
	public bool isDoubleSyncShot; //Field offset: 0x57B
	public bool isCameraInCenter; //Field offset: 0x57C
	public bool disableCameraCentering; //Field offset: 0x57D
	public bool isExoskelet; //Field offset: 0x57E
	public bool isGrenadeWeapon; //Field offset: 0x57F
	public bool isLoopShoot; //Field offset: 0x580
	public bool isLoopShootSound; //Field offset: 0x581
	public bool isDoubleJump; //Field offset: 0x582
	public bool isMechWeapon; //Field offset: 0x583
	public int criticalHitChance; //Field offset: 0x584
	public float criticalHitCoef; //Field offset: 0x588
	public bool shocker; //Field offset: 0x58C
	public float shockerDamageMultiplier; //Field offset: 0x590
	public float shockerRange; //Field offset: 0x594
	public bool isDoubleShoot2Rockets; //Field offset: 0x598
	public bool isAnimReloadAfterShoot; //Field offset: 0x599
	[Tooltip("Нужно ли продолжать проигрывать звук shoot если меняем оружие в этот момент (например гранаты: бросок, смена оружия, звук остановим если не стоит галочка)")]
	public bool isContinueSoundAfterChangeWeapon; //Field offset: 0x59A
	[HideInInspector]
	[SerializeField]
	internal string profileAnimationPath; //Field offset: 0x5A0
	public string groundEffectName; //Field offset: 0x5A8
	[丂不丆丆东业丕不丑]
	public bool useOnGroundEffectWithoutParent; //Field offset: 0x5B0
	[丛不丁丛丁专东上丕("Weapon is not from config")]
	public bool weaponIsNotFromConfig; //Field offset: 0x5B1
	[丂不丆丆东业丕不丑]
	public float lengthShootFromPrefab; //Field offset: 0x5B4
	[丛不丁丛丁专东上丕("Battle royale settings")]
	public Vector3 bonusLocalPosition; //Field offset: 0x5B8
	[丂不丆丆东业丕不丑]
	public Vector3 bonusLocalScale; //Field offset: 0x5C4
	public List<且与且丌丅专专不丕> InShopEffects; //Field offset: 0x5D0
	public List<EffectSound> EffectSounds; //Field offset: 0x5D8
	[Header("Auto targeting")]
	public bool IsActiveAim; //Field offset: 0x5E0
	private float 丅丘三三上丂丄丐丐; //Field offset: 0x5E4
	private BearInnerWeaponPars 丗丒丝丟丈世且丐东; //Field offset: 0x5E8
	private float 丕丝七且世丘下丐丅; //Field offset: 0x5F0
	private float 下丛下与丒丕丒丝丙; //Field offset: 0x5F4
	private float 丒丝丙世丗不专业下; //Field offset: 0x5F8
	[SerializeField]
	private InnerWeaponPars _innerWeaponPars; //Field offset: 0x600
	private SkinnedMeshRenderer[] 丒不丏东丛丒丙三万; //Field offset: 0x608
	private Player_move_c 丈三东业丞丟丝一万; //Field offset: 0x610
	private FirstPersonControlSharp 七与丗上丌七且专万; //Field offset: 0x618
	[SerializeField]
	private bool forcedHideArmorArms; //Field offset: 0x620
	[CompilerGenerated]
	private MinigunController <一不丒一丁丄丁丈业>k__BackingField; //Field offset: 0x628
	[CompilerGenerated]
	private GunBonesRotatorController <丑且东七丂七丒丕丕>k__BackingField; //Field offset: 0x630
	[Header("Пушки, которые встроены внутрь рук, вроде рук-базук(Нужна регенерация)")]
	[SerializeField]
	private bool isWeaponInsideHands; //Field offset: 0x638
	[Header("Для перчаток и прочего чтобы аватар не вылазил из пушки")]
	[SerializeField]
	internal bool useLowAvatarArms; //Field offset: 0x639
	private WeaponReloadEffect[] 丁一一丝世万东丄上; //Field offset: 0x640
	[CompilerGenerated]
	private readonly List<WeaponDeathEffect> <不丒丗专万丅丟丗万>k__BackingField; //Field offset: 0x648
	[SerializeField]
	private WeaponSecondTimeFireAction _secondTimeFireAction; //Field offset: 0x650
	[SerializeField]
	private WeaponChargeShield _chargeShield; //Field offset: 0x658
	[SerializeField]
	private WeaponSkinChanger skinChanger; //Field offset: 0x660
	[SerializeField]
	public WeaponUltimateAbility weaponUltimate; //Field offset: 0x668
	[CompilerGenerated]
	private bool <丘下丌与专丅丆丐丏>k__BackingField; //Field offset: 0x670
	[Header("Shop")]
	public string ShopId; //Field offset: 0x678
	public Vector3 positionShop; //Field offset: 0x680
	public Vector3 rotationShop; //Field offset: 0x68C
	public float scaleShop; //Field offset: 0x698
	private AnimationState 万丌丟丂丝丅丝业丁; //Field offset: 0x6A0
	public int armorPercent; //Field offset: 0x6A8
	internal 丕一且丟上不丙七丙 一丆与丂丈丟丘丐一; //Field offset: 0x6B0
	internal float 丑丗丅丑且丙丐丅一; //Field offset: 0x6B8
	public bool healingArea; //Field offset: 0x6BC
	public bool healingHimSelf; //Field offset: 0x6BD
	[SerializeField]
	internal float radiusHealing; //Field offset: 0x6C0
	private Nullable<float> 丒专专丞东丝不丟一; //Field offset: 0x6C4
	[SerializeField]
	internal bool regenArmorArea; //Field offset: 0x6CC
	[SerializeField]
	internal bool regenArmorHimSelf; //Field offset: 0x6CD
	[SerializeField]
	internal float regenArmorRadius; //Field offset: 0x6D0
	private Nullable<float> 上不丅丂丂丒丛丟不; //Field offset: 0x6D4
	private bool 东丒万丘丂丐丑业业; //Field offset: 0x6DC
	private GameObject 丕东丗丑丘丁丟丙丆; //Field offset: 0x6E0
	public bool Blik; //Field offset: 0x6E8
	private List<GameObject> 丗丘丄丑丞丛丛丒一; //Field offset: 0x6F0
	public bool campaignOnly; //Field offset: 0x6F8
	public bool CanBuy; //Field offset: 0x6F9
	public int countShootInBurst; //Field offset: 0x6FC
	internal float 与丟丄丐与丄丆且丟; //Field offset: 0x700
	public float[] damageByTier; //Field offset: 0x708
	public Vector2 damageRange; //Field offset: 0x710
	public DamageWeaponCollider damageWeaponCollider; //Field offset: 0x718
	public string daterMessage; //Field offset: 0x720
	public float[] dpses; //Field offset: 0x728
	public float ragdollImpulse; //Field offset: 0x730
	public bool DPSRememberWhenGet; //Field offset: 0x734
	public int fireRateShop; //Field offset: 0x738
	public float grenadeThrowTime; //Field offset: 0x73C
	public float grenadeUseTime; //Field offset: 0x740
	public List<BulletSpawnPoint> bulletSpawnPoints; //Field offset: 0x748
	public Vector3 gunPosition; //Field offset: 0x750
	public int inAppExtensionModifier; //Field offset: 0x75C
	[Header("DESIGNER (used for code generation)")]
	public bool IsRoyaleWeapon; //Field offset: 0x760
	public float loudnessScale; //Field offset: 0x764
	public GameObject MechAnimationObject; //Field offset: 0x768
	public GameObject[] noFillObjects; //Field offset: 0x770
	public int Probability; //Field offset: 0x778
	public float protectionEffectValue; //Field offset: 0x77C
	public ItemRarity rarity; //Field offset: 0x780
	public int scopeNum; //Field offset: 0x784
	public string[] scopesByAspectRatio; //Field offset: 0x788
	public 丝一且丞万丐丟丄丄 specialEffect; //Field offset: 0x790
	public float speedModifier; //Field offset: 0x794
	public string StorageId; //Field offset: 0x798
	public string Tag; //Field offset: 0x7A0
	public int tier; //Field offset: 0x7A8
	private float 不与丏一七专丐丂专; //Field offset: 0x7AC
	private float 上业业丁丑丌不与丑; //Field offset: 0x7B0
	public bool UseImagesFromFirstUpgrade; //Field offset: 0x7B4
	internal string 东与丑三丅丘业世东; //Field offset: 0x7B8
	[Space(10)]
	public int zoomShop; //Field offset: 0x7C0
	public bool useLegacyIdleAnimation; //Field offset: 0x7C4
	public bool useLegacyWalkAnimation; //Field offset: 0x7C5
	public bool disableDirectionAnimation; //Field offset: 0x7C6
	private bool 丘丛丈与丝世七丑与; //Field offset: 0x7C7
	public bool is3CatSpam; //Field offset: 0x7C8
	public bool for3CatSpam; //Field offset: 0x7C9
	private ItemRecord 丙丁丐丌丒业丏下世; //Field offset: 0x7D0
	private bool 丏丅专丂丂丁且业与; //Field offset: 0x7D8
	private int 且丈丙丗七丄丞世丝; //Field offset: 0x7DC
	private int 丟上丁下万丕丌不下; //Field offset: 0x7E0
	private Nullable<ItemRarity> 丌丄不丌丟丈丕丏丛; //Field offset: 0x7E4
	private float 业一三丄丐业丒与一; //Field offset: 0x7EC
	private float 专下三丝丑丘丘丂专; //Field offset: 0x7F0
	private float 丛丈丈一世丝东丒丑; //Field offset: 0x7F4
	private Renderer[] 一丘丟丙三世上丅三; //Field offset: 0x7F8
	private Animation 丙丆下丙丄且丆丅业; //Field offset: 0x800
	[CompilerGenerated]
	private WeaponAnimParticleEffects <丟专下丅丐下万万业>k__BackingField; //Field offset: 0x808
	private Transform 业丞丅三丁丞丟专丆; //Field offset: 0x810
	private string 丄不丙丄丆丘东丒且; //Field offset: 0x818
	private 丞世上丝万丏丛丗丂 丒丅丘丂丅丑丙丏丏; //Field offset: 0x820
	private float 丒与丐丐丞丅业万东; //Field offset: 0x828
	private bool 丟世下丅一丙专丞且; //Field offset: 0x82C
	private bool 下与丄丗上与专丞丄; //Field offset: 0x82D

	private AudioClip 一与丐丛丟一下上世
	{
		 get { } //Length: 287
	}

	private float 一丐丄七三丞丆丙七
	{
		 get { } //Length: 162
	}

	internal bool 一丗不世三丄与丙丈
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal bool 一丗丒丌丌丁丟丑与
	{
		 get { } //Length: 178
	}

	internal float 一丟世丙万丅且丞且
	{
		 get { } //Length: 162
	}

	internal float 丁下下丈业丞丟丐三
	{
		 get { } //Length: 392
	}

	internal bool 丁丑丏丄丘丄丌丛且
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal Texture 丁丑丘不下丑上丐丑
	{
		 get { } //Length: 143
	}

	internal bool 丁丕上丞下与丑丝三
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private AudioClip 丂丁专三且丞丑丞东
	{
		 get { } //Length: 143
	}

	internal AudioClip 丂七丄业且丅丐丙丟
	{
		 get { } //Length: 143
	}

	internal float 丂业东丟丄且丐丑不
	{
		 get { } //Length: 162
	}

	internal string 七万下三不丄专丈上
	{
		 get { } //Length: 144
	}

	internal bool 七丑专丏丒丑业一三
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal GameObject 七专丗丘丂三一东丛
	{
		 get { } //Length: 140
	}

	public float 七世丐丂丁一丝与丝
	{
		 get { } //Length: 189
	}

	internal float 丄丈丑上丅三专且丏
	{
		 get { } //Length: 162
	}

	internal bool 丅丈下下丐丅丝丗与
	{
		 get { } //Length: 19
	}

	internal GameObject 丅专下丘东丗丄上七
	{
		 get { } //Length: 140
	}

	internal AudioClip 丆万丌七一丟丟丕专
	{
		 get { } //Length: 287
	}

	private Vector2 丆下丐丂丆丆七丂丌
	{
		 get { } //Length: 174
	}

	internal bool 丆丑丅丅业丟丁世万
	{
		 get { } //Length: 8
	}

	internal bool 丆丒丑丟丄与丙不丁
	{
		 get { } //Length: 127
	}

	internal MinigunController 丆丘上丘一东丛下且
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public bool 万七丆丘丗业东丈不
	{
		 get { } //Length: 8
	}

	public float 万丅一三东丑世丐与
	{
		 get { } //Length: 189
	}

	public int 万丛丝丕丝丛一业业
	{
		 get { } //Length: 35
	}

	private SkinnedMeshRenderer[] 万东三丝丌丅丙丒一
	{
		 get { } //Length: 99
	}

	internal GunBonesRotatorController 万丞下丞丑世业丁丑
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal bool 丈丑丅丙丏丏丈丗且
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal bool 丈世丙丑丘丘下丗三
	{
		 get { } //Length: 232
	}

	internal ItemRecord 三丁七丆且三丟丝专
	{
		 get { } //Length: 142
	}

	internal AudioClip 三丆丑不丅丒专七东
	{
		 get { } //Length: 231
	}

	internal float 三上丄世丌丝丗下丌
	{
		 get { } //Length: 1410
	}

	internal AudioClip 上丑东丆丈世丝丟三
	{
		 get { } //Length: 143
	}

	internal float 下丁业三丄丗上七丁
	{
		 get { } //Length: 778
	}

	internal Vector2 下三且下世且东七丙
	{
		 get { } //Length: 944
	}

	internal int 下专万丕丏丝与丑丄
	{
		 get { } //Length: 594
	}

	private float 下丗专丄东东丘且不
	{
		 get { } //Length: 79
	}

	private float 下丙与丅丒与丝上丝
	{
		 get { } //Length: 175
	}

	public InnerWeaponPars 丌丐下丙不丏丈一业
	{
		 get { } //Length: 399
	}

	internal Transform 丌丛丄一丘丈丗丞丛
	{
		 get { } //Length: 143
	}

	internal 不丆丙丁丕丆丒丝丟 不丆丙丁丕丆丒丝丟
	{
		 get { } //Length: 194
	}

	internal Player_move_c 不丞丐丒丝丁上丝丛
	{
		 get { } //Length: 439
	}

	internal Transform 与丆丟丝专丗与下丘
	{
		 get { } //Length: 222
	}

	internal float 与丕丕丄丁丞不丌丕
	{
		 get { } //Length: 32
	}

	internal Dictionary<int, float> 与丛丐丐丈丘且丞上
	{
		 get { } //Length: 30
	}

	internal AudioClip 与东丄东一专丒丛丅
	{
		 get { } //Length: 143
	}

	internal float 与丞丏丌丄与世丅丑
	{
		 get { } //Length: 176
	}

	internal int 与丟丝丌丅与业丟丟
	{
		 get { } //Length: 311
	}

	public float 丏下万且丏丗丗丈丆
	{
		 get { } //Length: 247
	}

	private float 丏丏与且且且丅丟丒
	{
		 get { } //Length: 278
	}

	internal AudioClip 丐丅专丆东丁丗世上
	{
		 get { } //Length: 287
	}

	internal AudioClip 丐世丂与丙丌丗丟丌
	{
		 get { } //Length: 143
	}

	internal float 丑丂不七七丄东不丏
	{
		 get { } //Length: 162
	}

	internal Transform 丑与世丆不丕丕一丏
	{
		 get { } //Length: 143
	}

	internal GameObject 丑丒世丄丒丄丄丗丈
	{
		 get { } //Length: 180
	}

	private float 丑且丗不业丞丆世万
	{
		 get { } //Length: 816
	}

	internal GameObject[] 丑丕丌丒世下一丅丘
	{
		 get { } //Length: 140
	}

	internal bool 丑业上丙丒上下东丐
	{
		 get { } //Length: 171
	}

	private float 丑东东丗丆下丑丑不
	{
		 get { } //Length: 680
	}

	internal float 丑丟且与一与东不丞
	{
		 get { } //Length: 162
	}

	internal bool 丒丈丝业丒三丆一业
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal bool 丒上丘一丛东世丄与
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal bool 丒丛一一下丑丐丝业
	{
		 get { } //Length: 8
	}

	internal AudioClip 专丂东丛丑丞一丞丅
	{
		 get { } //Length: 858
	}

	internal float 专丈一丟丟丕下丁与
	{
		 get { } //Length: 444
	}

	internal bool 专三丑丁上一丗专丟
	{
		 get { } //Length: 249
	}

	public float 专丟丁丑丕丆丐丗丟
	{
		 get { } //Length: 162
	}

	internal WeaponReloadEffect[] 丗丐万且丁七丅丈丘
	{
		 get { } //Length: 8
	}

	internal string 丗丞与专万万世上丘
	{
		 get { } //Length: 439
	}

	internal bool 且丆丁且丈业丑丑丛
	{
		 get { } //Length: 97
	}

	internal Animation 丕上三丝丝专专丘丑
	{
		 get { } //Length: 296
	}

	internal AudioClip 丕与丏丑上丝与三专
	{
		 get { } //Length: 143
	}

	internal float 丕丐下业下丟且丘且
	{
		 get { } //Length: 405
	}

	internal Transform[] 丕丒七七三丆丕业丌
	{
		 get { } //Length: 140
	}

	private bool 丕且下且且丏丐丗丁
	{
		 get { } //Length: 186
	}

	public bool 世不丝丁丑且丙丛丑
	{
		 get { } //Length: 8
	}

	internal float 世丝丆下业万丟万丒
	{
		 get { } //Length: 9
	}

	internal float 世丟东丅丘丈七业丟
	{
		 get { } //Length: 162
	}

	private Renderer[] 丘丂业业丄丘下丗丈
	{
		 get { } //Length: 99
	}

	internal float 丘丑丟丌七丕专丙丐
	{
		 get { } //Length: 949
	}

	internal WeaponChargeShield 丘丙专且且不丁七业
	{
		 get { } //Length: 8
	}

	private bool 丘丟丛丙世丒一专丅
	{
		 get { } //Length: 47
	}

	internal float 丙丂丒丁不且业一丛
	{
		 get { } //Length: 686
	}

	internal bool 丙丌东且丈丈丏丅丄
	{
		 get { } //Length: 223
	}

	internal float 业丄丁丛一下下万万
	{
		 get { } //Length: 32
	}

	internal AudioClip 业丘丘丝丈且七丒丙
	{
		 get { } //Length: 143
	}

	internal List<WeaponDeathEffect> 业丟上丙丆丗世丌世
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal static string[] 丛万上丟丏丟万丟丂
	{
		 get { } //Length: 604
	}

	internal float 丛上且专业丌丅丄东
	{
		 get { } //Length: 1233
	}

	internal AudioClip 丛丑与世丑丐下丙丛
	{
		 get { } //Length: 143
	}

	internal WeaponAnimParticleEffects 丛丗七上丒专丄丄丈
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public float 丛丗丑丆丙丁丌丒业
	{
		 get { } //Length: 165
	}

	internal bool 丛丙不丑丗丞下下丅
	{
		 get { } //Length: 341
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"icon", "name", "description"})]
	internal static Dictionary<且与且丌丅专专不丕, ValueTuple<string, string, string>> 东丌丒丕专丂丑七丂
	{
		 get { } //Length: 78
	}

	private float 东不一丟丏东丅丆丘
	{
		 get { } //Length: 173
	}

	internal float 东丏丐丒丗丟业丑丌
	{
		 get { } //Length: 162
	}

	public int 东且一丕丐专丛丑丗
	{
		 get { } //Length: 263
	}

	internal AudioClip 东丕丏一丈丁丂不不
	{
		 get { } //Length: 287
	}

	internal bool 丝三丏丆世专业丏丙
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal int 丝上丂丁下丞下丈世
	{
		 get { } //Length: 144
	}

	internal bool 丝世丑丐世丞业丗上
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal WeaponSecondTimeFireAction 丞丕丏上上东丈上与
	{
		 get { } //Length: 8
	}

	private float 丟东万丛丕丘丅下专
	{
		 get { } //Length: 289
	}

	private static WeaponSounds() { }

	public WeaponSounds() { }

	private void Awake() { }

	public void FlamethrowerThroughParticlesSetPositions(List<Vector3> 丌专不丟丐丞不业万) { }

	public InnerWeaponPars get__innerPars() { }

	public int get_AmmoInClip() { }

	public float get_AutoAimDistance() { }

	public bool get_IsSectorsAOE() { }

	public bool get_IsWeaponInsideHands() { }

	public int get_PoisonCount() { }

	public float get_ShootDistanceBase() { }

	public float get_TeammateHealMultiplier() { }

	public float get_TeammateRegenArmorInRadiusMultiplier() { }

	public float get_ZoomFOV() { }

	public void HideFlamethrowerThroughParticles() { }

	private void LateUpdate() { }

	public bool NextHitCritAfterReloadCritical() { }

	public bool NextHitCritical() { }

	private void OnDestroy() { }

	public void OnValidate() { }

	public void SetArmRarity() { }

	public void SetNextHitCritAfterReloadCritical(bool 丈丘专丁丒万丄丒丝) { }

	public void SetNextHitCritical(bool 丈丘专丁丒万丄丒丝) { }

	private void Start() { }

	public void TrySetNextCritAfterReload() { }

	private void Update() { }

	internal void 一下东丗丆丅与一丑(bool 丆万专丌丌丈丗丈三) { }

	internal AudioClip 一丗丆万东专且丏丄() { }

	internal float 一丝丏一上下东丁丒() { }

	private float 丁下上丞丞丅丗丕与() { }

	internal int 丁丏一一丗万专一丑() { }

	private float 丁丑且丝丅丄丒丘丑() { }

	private SkinnedMeshRenderer[] 丁专丑丂业丏一不丕() { }

	private AudioClip 丁丛丌上丕丝世丏不() { }

	internal WeaponReloadEffect[] 丁丝万丙丟上丏丄丗() { }

	internal Transform[] 丂上丟丈丛丆专丄丄() { }

	internal Transform 丂不七不东丂下丞丕() { }

	internal bool 丂丏七七七且世与丟() { }

	internal static Dictionary<且与且丌丅专专不丕, ValueTuple<string, string, string>> 丂丛丙丂丙丏丛不丘() { }

	internal Texture 丂东不世三丌丘下七() { }

	internal bool 七万丛三丈丆丛丘专() { }

	[CompilerGenerated]
	internal bool 七丌一万与与世丆与() { }

	internal static void 七专下丒一世三丈丘(int 东且下丆丌专七上丒) { }

	[CompilerGenerated]
	private void 七业丗专万丝不丑丑(bool 丁丗世下七丒丑丏丒) { }

	internal void 丄丄上世丘丝丏丗丌(bool 丐丏下下万世与丕世) { }

	internal AudioClip 丄丆丕东丄丟丝三万() { }

	internal float 丄丒下丄丐世与丈上() { }

	internal 不丆丙丁丕丆丒丝丟 丄丒与业丅丐丁业丆() { }

	internal float 丅七丞丈丏丂三专丟() { }

	internal float 丅万一与丟丏丒丙丆() { }

	[CompilerGenerated]
	internal bool 丅三丞丘东丝丙丑丈() { }

	private Renderer[] 丅专东丏丆丞丗丂丘() { }

	internal static void 丅丞丝下七丅一丐丗(int 丞一丙丐业不丝丐丟) { }

	internal WeaponSecondTimeFireAction 丆丏一丌丈万丆丄丄() { }

	private void 丆丏丈丘上丈丐丛丛() { }

	internal bool 丆专丞丕丝丁丑丁上() { }

	internal string 丆丝丘丆世丘丘不丂() { }

	internal bool 万与丛丂丈业丟丒一() { }

	[CompilerGenerated]
	private void 万丑且且丛丙丗丌丝(bool 丁丗世下七丒丑丏丒) { }

	internal bool 万丙丅且与万东不丂() { }

	internal List<GameObject> 万丟不与与不丗丛不() { }

	internal float 丈一丑丏世丟专丑一(float 丕丕丘世万丘丈丙与 = 1, float 业三丄丗上且七一丂 = 0, bool 丆丄上上上丂丙丟丄 = false) { }

	internal Player_move_c 丈丈丄丕世业万专丞() { }

	private float 丈不丁上丌丏丞丛丝() { }

	internal void 丈专丅丟丑业丐丗下() { }

	internal float 丈丛世丛七专专丑丄() { }

	internal GameObject 丈丝丑丑上丑丅丑世() { }

	internal float 三下七丘丝专丟丞专() { }

	[CompilerGenerated]
	internal GunBonesRotatorController 三世与上一业丘丈丐() { }

	internal float 上丕业丗专丐丂丂丌() { }

	internal bool 上丞丙一丙丞下业丏() { }

	[CompilerGenerated]
	private void 下七丄不丒下业丅丂(bool 丁丗世下七丒丑丏丒) { }

	internal static WeaponSounds 下丗丅丆丑业上业丂(string 一丆下三万丒世世且) { }

	internal float 丌一丒丌丆且丏丆丕() { }

	internal bool 丌七东丟丁丆丙丌世() { }

	[CompilerGenerated]
	internal bool 丌丌专丁专丆上东上() { }

	internal string 丌业且丁丂丑丑丘一() { }

	[CompilerGenerated]
	private void 不丂丏丙丑世三七且(WeaponAnimParticleEffects 丁丗世下七丒丑丏丒) { }

	internal static void 不不丈东丁丘丟丏丏() { }

	internal GameObject 与一不丝业且丟专专() { }

	internal bool 与丁丟万上东与丒丝() { }

	internal void 与上丐不丆专丙丙业() { }

	[CompilerGenerated]
	internal bool 与上丘丂业上丗丕一() { }

	internal AudioClip 与丌丝丘丂丛丗不丏() { }

	internal bool 与丙丟丑丗七丈世丝() { }

	internal void 与丞丆丘丗丄丞七业() { }

	internal float 丏丈丛丛丐丗业且丝() { }

	internal int 丏不世东丏三一丟丆() { }

	[CompilerGenerated]
	internal bool 丏且丑丄丅丞上丏丐() { }

	[CompilerGenerated]
	internal bool 丏业丘丛七一下丝丅() { }

	internal AudioClip 丐一丕万丏万东丒丈() { }

	private bool 丐一东丁丒丙丏丟丗() { }

	[CompilerGenerated]
	internal bool 丐丂丘丅专下丑且丙() { }

	[CompilerGenerated]
	private void 丐丅丟下丌丄与专丑(bool 丁丗世下七丒丑丏丒) { }

	internal bool 丐下专丗丘丝丑丏丂() { }

	internal void 丐丞丝业丄丄丟丝专() { }

	private float 丑丆万东丝丐专丛丕() { }

	internal void 丑上七丐丞上丙世丄() { }

	internal float 丑丗丅丄专不丟上东() { }

	internal bool 丑世丟丒丒一丗不东() { }

	internal bool 丑业专丂丞丝上万万() { }

	[CompilerGenerated]
	internal bool 丒上丘丟丑丂业丘丝() { }

	[CompilerGenerated]
	private void 丒下业且丆三东不丕(MinigunController 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private void 丒丌三丑丆丞丞丅丘(bool 丁丗世下七丒丑丏丒) { }

	internal ItemRecord 丒与三丞丗丙丅丟丕() { }

	[CompilerGenerated]
	private void 丒与丝丝丗丛丗丙丑(GunBonesRotatorController 丁丗世下七丒丑丏丒) { }

	internal WeaponDeathEffectCheatDeath 丒丏下丗与丝不丌丕() { }

	internal Animation 丒丙丂丑丅丘一万不() { }

	internal int 丒业世丏丛丆且东丌() { }

	internal Transform 专丁丕丈丘丞丕不丅() { }

	[CompilerGenerated]
	private void 专丈丛丅丁丗丁丘且(bool 丁丗世下七丒丑丏丒) { }

	internal bool 专不上不丒丂丙丘丏(bool 丐丄一丑丑丐专丁丝) { }

	internal float 专世丈丌丕下丙丂丟() { }

	[CompilerGenerated]
	private void 专丞丗丝一东丁丒且(bool 丁丗世下七丒丑丏丒) { }

	internal void 丗丒丞丈万世丌丗丆() { }

	private float 丗专专丌丅丆丂三与() { }

	internal static string[] 丗丕万七丕丟上丂丞() { }

	internal AudioClip 且丘丆丈丑与丕丐丕() { }

	private GameObject 且丙东丞万七且丞业(int 丒丐丑万丝丗七丕丑) { }

	[CompilerGenerated]
	private void 且丞丂且世丑丙上丄(bool 丁丗世下七丒丑丏丒) { }

	private AudioClip 且丟丐丛丏丅丁与丛() { }

	[CompilerGenerated]
	internal WeaponAnimParticleEffects 丕丑丅与丗丕业丄且() { }

	internal GameObject 世丅丙专专丁丞丁丐() { }

	internal AudioClip 世上丄上七丛丞七业() { }

	internal AudioClip 世丌不丟万丆七丞丞() { }

	internal float 世丘丘丐世世上不丆() { }

	private void 世东业下丁三丟万专() { }

	internal float 丘丅不丒不不万与不() { }

	internal static int 丘上丈丂丝且丞下丕(int 丒丐丑万丝丗七丕丑) { }

	internal AudioClip 丘与不三丂丕丄丏丅() { }

	internal float 丘世丐丂七与丗丅世() { }

	internal Transform 丙上丕丝上丅万三丄() { }

	private float 丙丐与丞丗丙丝丁丟() { }

	internal bool 丙世丒东丙上东丆东() { }

	internal float 丙丘丆丑不不丑不丙() { }

	internal AudioClip 业丆丒三不丛丘丘专() { }

	internal Dictionary<int, float> 业上上上且丈丟三丆() { }

	private float 业下丞丟丄丄丅下丆() { }

	internal static bool 业丘丈一丏丁丐丂丈(int 东且下丆丌专七上丒) { }

	internal bool 丛万丝且丛丏丟丘丆() { }

	private bool 丛三万丝丏丘万世丑() { }

	[CompilerGenerated]
	internal MinigunController 丛不一一丌丂丒与丟() { }

	private Vector2 丛丗业丐东丝世下不() { }

	internal bool 丛丕下丕丁且丗丐丒() { }

	private float 东七东丆丅上丛丆丒() { }

	internal AudioClip 东丈丒专丈丑丝且丏() { }

	internal float 东丛丙丞丈下丂三丅() { }

	internal float 丝丁丝丅丒不下七七() { }

	internal Vector2 丝丗七丟专丁万上七() { }

	[CompilerGenerated]
	private void 丝丛专丙丘丙丙丐专(bool 丁丗世下七丒丑丏丒) { }

	internal bool 丞丁丆下丄丟丆丘世() { }

	internal float 丞七丕丏丛丏不一丁() { }

	[CompilerGenerated]
	internal List<WeaponDeathEffect> 丞丌一丅与万丞丘且() { }

	internal AudioClip 丞与业丒世丆丈万专() { }

	internal void 丞丒丈万丙丁丙丙丝(丑丘东丒世丑丑下丗 万丌丛三丅丝世下专) { }

	internal float 丞丗业丈与丝丌专丘() { }

	internal void 丞且丑丟丗且东丁丘() { }

	internal GameObject[] 丞丞丁丗下丂万丈且() { }

	internal WeaponChargeShield 丟丁丅丗丛且丙丞丞() { }

	internal AudioClip 丟丈丞丟专且一丛丒() { }

	[CompilerGenerated]
	internal bool 丟三世丗七丆丆丐丑() { }

	internal float 丟上丙七上世丏丈丂() { }

}
