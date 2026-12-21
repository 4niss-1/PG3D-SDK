//Type is in global namespace

public sealed class WeaponSounds : PGBehaviour
{
	internal enum 一三丒丏丈下丂上世 : int
	{
		Sheep = 0,
		Beetle = 1,
		Mutant = 2,
		Cube = 3,
		AncKnow = 4,
	}

	internal enum 丁一丄丈丈世丝一且 : int
	{
		None = -1,
		PlayerShield = 0,
	}

	internal enum 丄丗丈且丘三不丏丆 : int
	{
		Railgun = 0,
	}

	internal enum 丅丑丒丈一世丞丄丐 : int
	{
		X = 0,
		Y = 1,
		Z = 2,
	}

	internal enum 不不丈且丙下七丞丘 : int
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

	internal enum 丏一丈丑专丕丂丛丛 : int
	{
		HeadMagnifier = 0,
		Polymorpher = 1,
		Dash = 2,
		Harpoon = 3,
	}

	internal enum 世丆业三下丟一丙丈 : int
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

	internal enum 丘下丞丞一一丈丒丟 : int
	{
		None = -1,
		Standart = 0,
	}

	internal enum 丟丐丐东三丙丏丛丗 : int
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

	internal const string 丝七下七丁七丈丞不; //Field offset: 0x0
	private const float 丒丗丟世丝丑专上且; //Field offset: 0x0
	private const float 丌业丅丘丞七丟丑丑; //Field offset: 0x0
	internal static Dictionary<Int32, Int32> 七丁下专丛丑不下且; //Field offset: 0x0
	internal static readonly string 丟丅七丕丄世丅丙丝; //Field offset: 0x8
	internal static readonly string 下丁万丑丒不丗丏与; //Field offset: 0x10
	internal static readonly string 丏业丆丝丛与万丕丄; //Field offset: 0x18
	internal static readonly string 丒东丄七万不不专业; //Field offset: 0x20
	internal static readonly string 丒丗万丌丗丘丆丄与; //Field offset: 0x28
	internal static readonly string 不丐业丐丘丌丒万东; //Field offset: 0x30
	internal static readonly string 一七丞专七与业丕上; //Field offset: 0x38
	internal static readonly string 七丅丝世丞丙东丏丐; //Field offset: 0x40
	internal static readonly string 一丕丗专不丐丌丑丂; //Field offset: 0x48
	internal static readonly string 七不一上丌丂丞东丛; //Field offset: 0x50
	internal static readonly string 不与不丂与专万丌丞; //Field offset: 0x58
	internal static readonly string 丒万丌丏丄丞丂万丝; //Field offset: 0x60
	internal static readonly string 丄丕丝万专丈丁万一; //Field offset: 0x68
	internal static readonly string 丞丕且东丈三丞丞丈; //Field offset: 0x70
	internal static readonly string 丏与丘与业与上万丝; //Field offset: 0x78
	internal static readonly string 三丂丑且丘且世丌丐; //Field offset: 0x80
	internal static readonly string 丐不丌下丆与下丟万; //Field offset: 0x88
	private static String[] 丏专丂丘丒下丗下丆; //Field offset: 0x90
	public static String[] alternativeNames; //Field offset: 0x98
	internal static Vector2 专丁丒丐丒一丏业丑; //Field offset: 0xA0
	internal static float 东丗且丕丌丞一下万; //Field offset: 0xA8
	internal static bool 丆丒不下丏下丁七七; //Field offset: 0xAC
	internal static bool 与丛业丘丞下不丈丅; //Field offset: 0xAD
	internal static bool 丒上业丒业丂丐丏丅; //Field offset: 0xAE
	internal static bool 丕专丒丘丛丛世丝丈; //Field offset: 0xAF
	[CompilerGenerated]
	private bool <丙丈业丄丂东业丕丗>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private bool <不下丑丗丝丑丌一且>k__BackingField; //Field offset: 0x51
	[CompilerGenerated]
	private bool <丒丄丗一丆丁东与万>k__BackingField; //Field offset: 0x52
	[CompilerGenerated]
	private bool <上丝上丐丟万丑丟三>k__BackingField; //Field offset: 0x53
	[CompilerGenerated]
	private bool <丟下上与丟七丞丛上>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private bool <丟丛一丆丒丘丕丒丆>k__BackingField; //Field offset: 0x55
	[CompilerGenerated]
	private bool <丁丌丘与丑丐东且丛>k__BackingField; //Field offset: 0x56
	[CompilerGenerated]
	private bool <丐世世丒业丈七丞与>k__BackingField; //Field offset: 0x57
	private 丕上且丏丂世丌丈丈 专下业丄七丕丟丛丄; //Field offset: 0x58
	[Tooltip("Место нахождение оружия в нижнем баре игрока (раскладке)")]
	[丆业万丕丏丑不世世("Common")]
	public int categoryNabor; //Field offset: 0x60
	public Int32[] filterMap; //Field offset: 0x68
	public 世丆业三下丟一丙丈 typeDead; //Field offset: 0x70
	public int ammoInClip; //Field offset: 0x74
	public int InitialAmmo; //Field offset: 0x78
	public int maxAmmo; //Field offset: 0x7C
	public int ammoForBonusShotMelee; //Field offset: 0x80
	public int ammoFromBonus; //Field offset: 0x84
	public string localizeWeaponKey; //Field offset: 0x88
	public CustomInvisMaterialConfig[] CustomInvisShaderConfigs; //Field offset: 0x90
	[丕丒东七且不七七丟]
	public string alternativeName; //Field offset: 0x98
	[丆业万丕丏丑不世世("EventAndClan")]
	public bool IsEvent; //Field offset: 0xA0
	public bool IsCraftFromSet; //Field offset: 0xA1
	public bool IsCraft; //Field offset: 0xA2
	[丕丒东七且不七七丟]
	public bool IsClansCraft; //Field offset: 0xA3
	[丆业万丕丏丑不世世("Scatter")]
	public float tekKoof; //Field offset: 0xA4
	public float upKoofFire; //Field offset: 0xA8
	public float downKoofFirst; //Field offset: 0xAC
	public float downKoof; //Field offset: 0xB0
	internal float 丏世且世丕世丐三丆; //Field offset: 0xB4
	[SerializeField]
	private float timerForTekKoofVisual; //Field offset: 0xB8
	[SerializeField]
	private float timerForTekKoofVisualByFireRate; //Field offset: 0xBC
	public float timeForTekKoofVisual; //Field offset: 0xC0
	[SerializeField]
	private bool firstShotScatter; //Field offset: 0xC4
	internal float 世世丐丛与丆丞下丈; //Field offset: 0xC8
	[SerializeField]
	private float moveScatterCoeff; //Field offset: 0xCC
	[SerializeField]
	private bool instantHorizontalMoveScatterCoeff; //Field offset: 0xD0
	[SerializeField]
	private bool instantVerticalMoveScatterCoeff; //Field offset: 0xD1
	[SerializeField]
	private bool scatterInversion; //Field offset: 0xD2
	[SerializeField]
	[丕丒东七且不七七丟]
	private bool enableRocketScatter; //Field offset: 0xD3
	[Tooltip("Есть ли у этого оружия зум (прицел)")]
	[丆业万丕丏丑不世世("Zoom")]
	public bool isZooming; //Field offset: 0xD4
	public bool zoomXray; //Field offset: 0xD5
	[SerializeField]
	internal 且与与与丒专丒丈丘 xRayType; //Field offset: 0xD8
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
	[丕丒东七且不七七丟]
	public float zoomSensitivityMultiplierOverride; //Field offset: 0x10C
	[FormerlySerializedAs("startZone")]
	[丆业万丕丏丑不世世("ZoomScatter")]
	public Vector2 startZoneZoom; //Field offset: 0x110
	[FormerlySerializedAs("maxKoof")]
	public float maxKoofZoom; //Field offset: 0x118
	[FormerlySerializedAs("upKoofFire")]
	public float upKoofFireZoom; //Field offset: 0x11C
	[FormerlySerializedAs("downKoofFirst")]
	public float downKoofFirstZoom; //Field offset: 0x120
	[FormerlySerializedAs("downKoof")]
	public float downKoofZoom; //Field offset: 0x124
	internal float 丟丏一丁丑丟丒丏三; //Field offset: 0x128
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
	[丕丒东七且不七七丟]
	public float recoilCoeffZoom; //Field offset: 0x138
	[丆业万丕丏丑不世世("Shields Penetration")]
	public bool ignoreBarrier; //Field offset: 0x13C
	public bool ignoreSlyWolf; //Field offset: 0x13D
	public bool ignoreReflector; //Field offset: 0x13E
	[Tooltip("Для всех видов оружия - совмещает три настройки выше и показывает эффект")]
	public bool IsBarrierAgression; //Field offset: 0x13F
	[SerializeField]
	[丕丒东七且不七七丟]
	internal string BarrierAgressionVFX; //Field offset: 0x140
	[丆业万丕丏丑不世世("Bazooka")]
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
	public Int32[] bazookaRandomRockets; //Field offset: 0x190
	[丕丒东七且不七七丟]
	public bool bazookaUltimateShoot; //Field offset: 0x198
	[丆业万丕丏丑不世世("Melee")]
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
	[丕丒东七且不七七丟]
	public float BackstabMultiplier; //Field offset: 0x1C8
	[丆业万丕丏丑不世世("Bullet")]
	public int countShots; //Field offset: 0x1CC
	public 不不丈且丙下七丞丘 typeTracer; //Field offset: 0x1D0
	public bool bulletBreakout; //Field offset: 0x1D4
	public bool bulletExplode; //Field offset: 0x1D5
	public bool isShotGun; //Field offset: 0x1D6
	public bool bulletSuperBreakout; //Field offset: 0x1D7
	public 丘下丞丞一一丈丒丟 typeHole; //Field offset: 0x1D8
	public float bulletDelay; //Field offset: 0x1DC
	public bool bulletDelayHideTracer; //Field offset: 0x1E0
	[丕丒东七且不七七丟]
	public float shootDelay; //Field offset: 0x1E4
	[丆业万丕丏丑不世世("Railgun")]
	public bool freezer; //Field offset: 0x1E8
	public int countReflectionRay; //Field offset: 0x1EC
	public bool railgun; //Field offset: 0x1F0
	public string railName; //Field offset: 0x1F8
	public bool railgunStopAtWall; //Field offset: 0x200
	[丕丒东七且不七七丟]
	public bool useSpawnPointRotationOnFreezer; //Field offset: 0x201
	[丆业万丕丏丑不世世("Charge")]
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
	[丕丒东七且不七七丟]
	public float SlowdownChargeRadius; //Field offset: 0x23C
	[丆业万丕丏丑不世世("Effects")]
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
	internal 万丅上丏丈世丙丝丗 poisonType; //Field offset: 0x260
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
	internal 丐丆丙万专丞丕丄世 blindEffect; //Field offset: 0x2DC
	public float isBlindEffectTime; //Field offset: 0x2E0
	[Header("Heal Effect")]
	public bool isCustomHealEffect; //Field offset: 0x2E4
	[SerializeField]
	internal 丐丆丙万专丞丕丄世 customHealEffect; //Field offset: 0x2E8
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
	[丕丒东七且不七七丟]
	private int _numShotsForInstantReload; //Field offset: 0x330
	[丆业万丕丏丑不世世("DamageBoostBuff")]
	public bool teammateDamageBoostBuff; //Field offset: 0x334
	public float teammateDamageBoostRadius; //Field offset: 0x338
	public float teammateDamageBoostMultiplier; //Field offset: 0x33C
	public float teammateDamageBoostZoneTime; //Field offset: 0x340
	[丕丒东七且不七七丟]
	public float teammateDamageBoostBuffTime; //Field offset: 0x344
	[丆业万丕丏丑不世世("Dash")]
	public bool isDash; //Field offset: 0x348
	public float dashMaxImpulse; //Field offset: 0x34C
	public float dashDecaySpeed; //Field offset: 0x350
	[丕丒东七且不七七丟]
	public float dashDeltaImpact; //Field offset: 0x354
	[丆业万丕丏丑不世世("Harpoon")]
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
	[丕丒东七且不七七丟]
	public float harpoonMinDistance; //Field offset: 0x388
	[丆业万丕丏丑不世世("Polymorph")]
	public bool polymorpher; //Field offset: 0x38C
	public float polymorphDuarationTime; //Field offset: 0x390
	public 一三丒丏丈下丂上世 polymorphType; //Field offset: 0x394
	[丕丒东七且不七七丟]
	public float polymorphMaxHealth; //Field offset: 0x398
	[丆业万丕丏丑不世世("Snow Storm")]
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
	[丕丒东七且不七七丟]
	public float snowStormAttractDuration; //Field offset: 0x3B4
	[丆业万丕丏丑不世世("Armory preview")]
	public string armoryPreviewName; //Field offset: 0x3B8
	[丕丒东七且不七七丟]
	public bool useTextureSkinForArmoryPreview; //Field offset: 0x3C0
	[丆业万丕丏丑不世世("Damage Reflection")]
	public bool isDamageReflection; //Field offset: 0x3C1
	public bool isDamageAbsorption; //Field offset: 0x3C2
	[Range(0, 1)]
	[丕丒东七且不七七丟]
	public float damageReflectionValue; //Field offset: 0x3C4
	[丆业万丕丏丑不世世("Can affect allies")]
	[丕丒东七且不七七丟]
	public bool canAffectAllies; //Field offset: 0x3C8
	[丆业万丕丏丑不世世("Shield Put Buff")]
	public bool isShielder; //Field offset: 0x3C9
	public int shieldPrefabID; //Field offset: 0x3CC
	public 丁丅丏一丒丟不丑丙 shieldEffectType; //Field offset: 0x3D0
	public float shieldPutValue; //Field offset: 0x3D4
	[丕丒东七且不七七丟]
	public float shieldDuration; //Field offset: 0x3D8
	[丆业万丕丏丑不世世("Killed target explode")]
	public bool isKilledTargetExplode; //Field offset: 0x3DC
	public float killedTargetExplosionRadiusDamage; //Field offset: 0x3E0
	public float killedTargetExplosionRadiusDamageSelf; //Field offset: 0x3E4
	public float killedTargetExplosionDamageMultiplier; //Field offset: 0x3E8
	[丕丒东七且不七七丟]
	public string explosionNameForKilledTarget; //Field offset: 0x3F0
	[丆业万丕丏丑不世世("Coin Drop")]
	public bool isCoinDrop; //Field offset: 0x3F8
	[丕丒东七且不七七丟]
	public float coinDropChance; //Field offset: 0x3FC
	[丆业万丕丏丑不世世("Ammo Restore")]
	public bool ammoRestoreShootTemplate; //Field offset: 0x400
	[Range(0, 1)]
	public float ammoRestorePercent; //Field offset: 0x404
	public bool isAmmoRestore; //Field offset: 0x408
	public int ammoRestoreNumber; //Field offset: 0x40C
	[丕丒东七且不七七丟]
	public float ammoRestoreTime; //Field offset: 0x410
	[丆业万丕丏丑不世世("Flamethrower")]
	public bool flamethrower; //Field offset: 0x414
	public bool isSimpleFlamethrower; //Field offset: 0x415
	internal float 上下下专且万专丑七; //Field offset: 0x418
	public bool dotFlamethrower; //Field offset: 0x41C
	public float dotTimeFlamethrower; //Field offset: 0x420
	public bool dotFlameTimeIsDependedOnChargeTime; //Field offset: 0x424
	public bool dotFlameDamageIsDependedOnChargeTime; //Field offset: 0x425
	public GameObject flamethrowerHitParticleExample; //Field offset: 0x428
	public bool throughEnemiesFlamethrower; //Field offset: 0x430
	public bool IsFlamethrowerLightning; //Field offset: 0x431
	public float FlamethrowerLightningRadius; //Field offset: 0x434
	public uint CountJumpFlamethrowerLightning; //Field offset: 0x438
	public Single[] FlamethrowerLightningDamageMultipliers; //Field offset: 0x440
	[丕丒东七且不七七丟]
	public float FlamethrowerLightningJumpInterval; //Field offset: 0x448
	[丆业万丕丏丑不世世("Frost Sword")]
	public bool isFrostSword; //Field offset: 0x44C
	public float frostDamageMultiplier; //Field offset: 0x450
	public float frostRadius; //Field offset: 0x454
	public bool isFrostSwordUseAngle; //Field offset: 0x458
	public float frostSwordAngle; //Field offset: 0x45C
	[丕丒东七且不七七丟]
	public float frostSwordnTime; //Field offset: 0x460
	[丆业万丕丏丑不世世("Invisible")]
	public bool isInvisibleReload; //Field offset: 0x464
	public bool isInvisibleAfterKill; //Field offset: 0x465
	public float invisibleAfterKillTime; //Field offset: 0x468
	public bool firstKillCritical; //Field offset: 0x46C
	public bool isInvisibleAfterRespawn; //Field offset: 0x46D
	public float invisibleAfterRespawnTime; //Field offset: 0x470
	[SerializeField]
	[丕丒东七且不七七丟]
	internal 丂丕七丏专丘丒丘丛 invisibleParticlesType; //Field offset: 0x474
	[丆业万丕丏丑不世世("Buff Points")]
	public bool isBuffPoints; //Field offset: 0x478
	public float buffPointsRevenge; //Field offset: 0x47C
	public bool buffPointsRevengeDesigner; //Field offset: 0x480
	public float buffBonusPointsForKill; //Field offset: 0x484
	public bool buffPointsKillDesigner; //Field offset: 0x488
	public float buffBonusPointsForAssist; //Field offset: 0x48C
	public bool buffPointsAssistDesigner; //Field offset: 0x490
	[丕丒东七且不七七丟]
	public float buffPointsOther; //Field offset: 0x494
	[丆业万丕丏丑不世世("ShotgunV2")]
	public float shotgunMinDamageCoef; //Field offset: 0x498
	public float shotgunOverDamageDistance; //Field offset: 0x49C
	[丕丒东七且不七七丟]
	public float shotgunOverDamageCoef; //Field offset: 0x4A0
	[丆业万丕丏丑不世世("Sectors AOE")]
	public bool isSectorsAOE; //Field offset: 0x4A4
	public float sectorsAOEAngleFront; //Field offset: 0x4A8
	public float sectorsAOEAngleBack; //Field offset: 0x4AC
	public float sectorsAOEDamageMultiplierFront; //Field offset: 0x4B0
	public float sectorsAOEDamageMultiplierSide; //Field offset: 0x4B4
	public float sectorsAOEDamageMultiplierBack; //Field offset: 0x4B8
	[丕丒东七且不七七丟]
	public float sectorsAOERadiusSectorsAoE; //Field offset: 0x4BC
	[丆业万丕丏丑不世世("Portal gun")]
	public bool portalGun; //Field offset: 0x4C0
	public bool isPortalExplosion; //Field offset: 0x4C1
	[SerializeField]
	[Tooltip("если тру, то не используем градиент портала, а используем цвет из префаба портала")]
	internal bool _notUsePortalGunGradient; //Field offset: 0x4C2
	public Gradient portalGunGradient; //Field offset: 0x4C8
	[SerializeField]
	[丕丒东七且不七七丟]
	internal 且一上业东七丒丞不 portalType; //Field offset: 0x4D0
	[丆业万丕丏丑不世世("Armor regeneration")]
	public bool isArmorRegeneration; //Field offset: 0x4D4
	public float armorRegenerationPercent; //Field offset: 0x4D8
	[丕丒东七且不七七丟]
	public float armorRegenerationTime; //Field offset: 0x4DC
	[丆业万丕丏丑不世世("Ammo Steal")]
	public bool isAmmoSteal; //Field offset: 0x4E0
	[丕丒东七且不七七丟]
	public float ammoStealPercent; //Field offset: 0x4E4
	[丆业万丕丏丑不世世("IsZoom")]
	public float zoomDamageMultiplier; //Field offset: 0x4E8
	public float shootDistanceIfZoom; //Field offset: 0x4EC
	[丕丒东七且不七七丟]
	public 丄丗丈且丘三不丏丆[] ifIsZoom; //Field offset: 0x4F0
	[丆业万丕丏丑不世世("IsFullCharged")]
	public 丏一丈丑专丕丂丛丛[] ifIncompleteCharged; //Field offset: 0x4F8
	[丕丒东七且不七七丟]
	public 丏一丈丑专丕丂丛丛[] ifFullCharged; //Field offset: 0x500
	[丆业万丕丏丑不世世("Increased Damage From Kill")]
	public bool isIncreasedDamageFromKill; //Field offset: 0x508
	public float damageMultiplier; //Field offset: 0x50C
	[丕丒东七且不七七丟]
	public int maxStackIncreasedDamage; //Field offset: 0x510
	[丆业万丕丏丑不世世("Increased Damage From Headshot")]
	public bool isIncreasedDamageFromHeadShot; //Field offset: 0x514
	public float damageMultiplierAfterHeadshot; //Field offset: 0x518
	[丕丒东七且不七七丟]
	public int maxStackIncreasedDamageAfterHeadshot; //Field offset: 0x51C
	[丆业万丕丏丑不世世("ElectricShock")]
	public bool isElectricShock; //Field offset: 0x520
	[Range(0, 1)]
	public float electricShockCoeff; //Field offset: 0x524
	[丕丒东七且不七七丟]
	public float electricShockTime; //Field offset: 0x528
	[丆业万丕丏丑不世世("Fast After Kill")]
	public bool isFastAfterKill; //Field offset: 0x52C
	public float fastMultiplier; //Field offset: 0x530
	public int maxStackAfterKill; //Field offset: 0x534
	[丕丒东七且不七七丟]
	public float timeFastAfterKill; //Field offset: 0x538
	[丆业万丕丏丑不世世("Critical Setting")]
	public bool isCriticalHitAfterReload; //Field offset: 0x53C
	public float criticalHitAfterReloadChance; //Field offset: 0x540
	[丕丒东七且不七七丟]
	public float criticalHitAfterReloadCoef; //Field offset: 0x544
	[丆业万丕丏丑不世世("Overlay Setting")]
	public GameObject overlayHatEndMask; //Field offset: 0x548
	[丕丒东七且不七七丟]
	public GameObject cameraSfxPrefab; //Field offset: 0x550
	[丆业万丕丏丑不世世("Optical Damage")]
	public bool isOpticalDamage; //Field offset: 0x558
	[丕丒东七且不七七丟]
	public bool isOpticalChainDamage; //Field offset: 0x559
	[丆业万丕丏丑不世世("GadgetBlockerArea")]
	public bool isGadgetBlockerArea; //Field offset: 0x55A
	public float areaGadgetBlockRadius; //Field offset: 0x55C
	public float areaGadgetBlockTickIntervalDelay; //Field offset: 0x560
	public float areaGadgetBlockEffectDuration; //Field offset: 0x564
	[丕丒东七且不七七丟]
	public bool areaGadgetBlockCheckWall; //Field offset: 0x568
	[丆业万丕丏丑不世世("Other")]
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
	[丕丒东七且不七七丟]
	public bool useOnGroundEffectWithoutParent; //Field offset: 0x5B0
	[丆业万丕丏丑不世世("Weapon is not from config")]
	public bool weaponIsNotFromConfig; //Field offset: 0x5B1
	[丕丒东七且不七七丟]
	public float lengthShootFromPrefab; //Field offset: 0x5B4
	[丆业万丕丏丑不世世("Battle royale settings")]
	public Vector3 bonusLocalPosition; //Field offset: 0x5B8
	[丕丒东七且不七七丟]
	public Vector3 bonusLocalScale; //Field offset: 0x5C4
	public List<丟丐丐东三丙丏丛丗> InShopEffects; //Field offset: 0x5D0
	public List<EffectSound> EffectSounds; //Field offset: 0x5D8
	[Header("Auto targeting")]
	public bool IsActiveAim; //Field offset: 0x5E0
	private float 与不丘丐丁与东丈丐; //Field offset: 0x5E4
	private BearInnerWeaponPars 丒丆七东且丂丈丁丕; //Field offset: 0x5E8
	private float 世丘三专丟丄一丒丈; //Field offset: 0x5F0
	private float 丈丅丗丁丆丁东丆丘; //Field offset: 0x5F4
	private float 丗丟丕丝一丁上丅世; //Field offset: 0x5F8
	[SerializeField]
	private InnerWeaponPars _innerWeaponPars; //Field offset: 0x600
	private SkinnedMeshRenderer[] 丑丕丒丙一丌丂丟七; //Field offset: 0x608
	private Player_move_c 上丝丄丂丞专专专丗; //Field offset: 0x610
	private FirstPersonControlSharp 专专万丞与丁丞丕万; //Field offset: 0x618
	[SerializeField]
	private bool forcedHideArmorArms; //Field offset: 0x620
	[CompilerGenerated]
	private MinigunController <丕丏丕丝丂万丈丄一>k__BackingField; //Field offset: 0x628
	[CompilerGenerated]
	private GunBonesRotatorController <丆丂丈上丄不丅丒丙>k__BackingField; //Field offset: 0x630
	[Header("Пушки, которые встроены внутрь рук, вроде рук-базук(Нужна регенерация)")]
	[SerializeField]
	private bool isWeaponInsideHands; //Field offset: 0x638
	[Header("Для перчаток и прочего чтобы аватар не вылазил из пушки")]
	[SerializeField]
	internal bool useLowAvatarArms; //Field offset: 0x639
	private WeaponReloadEffect[] 万丏丝一万丄东丝不; //Field offset: 0x640
	[CompilerGenerated]
	private readonly List<WeaponDeathEffect> <丏世业丏上上专丛一>k__BackingField; //Field offset: 0x648
	[SerializeField]
	private WeaponSecondTimeFireAction _secondTimeFireAction; //Field offset: 0x650
	[SerializeField]
	private WeaponChargeShield _chargeShield; //Field offset: 0x658
	[SerializeField]
	private WeaponSkinChanger skinChanger; //Field offset: 0x660
	[SerializeField]
	public WeaponUltimateAbility weaponUltimate; //Field offset: 0x668
	[CompilerGenerated]
	private bool <丗丆丕上丈七丑东下>k__BackingField; //Field offset: 0x670
	[Header("Shop")]
	public string ShopId; //Field offset: 0x678
	public Vector3 positionShop; //Field offset: 0x680
	public Vector3 rotationShop; //Field offset: 0x68C
	public float scaleShop; //Field offset: 0x698
	private AnimationState 丑丗业丄七上丒丄万; //Field offset: 0x6A0
	public int armorPercent; //Field offset: 0x6A8
	internal 且世丛东一丞丁世丛 丟丁一三丘丕丆丛丌; //Field offset: 0x6B0
	internal float 丁且丟专不丌丒丐不; //Field offset: 0x6B8
	public bool healingArea; //Field offset: 0x6BC
	public bool healingHimSelf; //Field offset: 0x6BD
	[SerializeField]
	internal float radiusHealing; //Field offset: 0x6C0
	private Nullable<Single> 丗丄丌丐丆丕业丗丆; //Field offset: 0x6C4
	[SerializeField]
	internal bool regenArmorArea; //Field offset: 0x6CC
	[SerializeField]
	internal bool regenArmorHimSelf; //Field offset: 0x6CD
	[SerializeField]
	internal float regenArmorRadius; //Field offset: 0x6D0
	private Nullable<Single> 丌东丌专丛业丗丘万; //Field offset: 0x6D4
	private bool 业丛不与丁丄丞丆丝; //Field offset: 0x6DC
	private GameObject 丑丅东丌丟上丗丟七; //Field offset: 0x6E0
	public bool Blik; //Field offset: 0x6E8
	private List<GameObject> 七丄且丁丘丐丏与丝; //Field offset: 0x6F0
	public bool campaignOnly; //Field offset: 0x6F8
	public bool CanBuy; //Field offset: 0x6F9
	public int countShootInBurst; //Field offset: 0x6FC
	internal float 与丐世丄丑丕东丐丅; //Field offset: 0x700
	public Single[] damageByTier; //Field offset: 0x708
	public Vector2 damageRange; //Field offset: 0x710
	public DamageWeaponCollider damageWeaponCollider; //Field offset: 0x718
	public string daterMessage; //Field offset: 0x720
	public Single[] dpses; //Field offset: 0x728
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
	public String[] scopesByAspectRatio; //Field offset: 0x788
	public 丁一丄丈丈世丝一且 specialEffect; //Field offset: 0x790
	public float speedModifier; //Field offset: 0x794
	public string StorageId; //Field offset: 0x798
	public string Tag; //Field offset: 0x7A0
	public int tier; //Field offset: 0x7A8
	private float 丟万与丁且东下丙世; //Field offset: 0x7AC
	private float 世丏东丒世丏丐专丏; //Field offset: 0x7B0
	public bool UseImagesFromFirstUpgrade; //Field offset: 0x7B4
	internal string 丕丘专丝万丟丂丐丟; //Field offset: 0x7B8
	[Space(10)]
	public int zoomShop; //Field offset: 0x7C0
	public bool useLegacyIdleAnimation; //Field offset: 0x7C4
	public bool useLegacyWalkAnimation; //Field offset: 0x7C5
	public bool disableDirectionAnimation; //Field offset: 0x7C6
	private bool 丐丙丑业丁不且三丕; //Field offset: 0x7C7
	public bool is3CatSpam; //Field offset: 0x7C8
	public bool for3CatSpam; //Field offset: 0x7C9
	private ItemRecord 专丝东丁三丞业丐丝; //Field offset: 0x7D0
	private bool 与上丆三丈一丈与丅; //Field offset: 0x7D8
	private int 丙万丄业丄丐下三七; //Field offset: 0x7DC
	private int 丗丝丏丐丙丟丙三丘; //Field offset: 0x7E0
	private Nullable<ItemRarity> 丗丆丁不丝丈丛东七; //Field offset: 0x7E4
	private float 丙专一丅丗丁且丟丕; //Field offset: 0x7EC
	private float 且丌不专丟丈上三丐; //Field offset: 0x7F0
	private float 丄丗丗丄丒丕丅东丗; //Field offset: 0x7F4
	private Renderer[] 丄丑东下丅且丞上丕; //Field offset: 0x7F8
	private Animation 丘丅丝世不三万丗丕; //Field offset: 0x800
	[CompilerGenerated]
	private WeaponAnimParticleEffects <丂与丛丟下丒丄丝丗>k__BackingField; //Field offset: 0x808
	private Transform 世丆丙丛丙丐丑上丞; //Field offset: 0x810
	private string 丁一丏下下下丞三丁; //Field offset: 0x818
	private 丐丑下丑丄上下丑丌 丝业丂与丒丌东丈上; //Field offset: 0x820
	private float 丂丗丙专丞丝上丞丞; //Field offset: 0x828
	private bool 专丟丘东东丕世下万; //Field offset: 0x82C
	private bool 丅上与且一三丝丘丁; //Field offset: 0x82D

	internal bool 一丐丆丒丈三世丁丄
	{
		internal get { } //Length: 232
	}

	internal AudioClip 一丑业丙丒万丛丅业
	{
		internal get { } //Length: 143
	}

	internal WeaponSecondTimeFireAction 一且丂世丐丕上东东
	{
		internal get { } //Length: 8
	}

	internal bool 一丝丘丛丛丒万丞丒
	{
		internal get { } //Length: 249
	}

	public bool 丁丈丑上且丌东丘丁
	{
		 get { } //Length: 8
	}

	internal Transform 丁丕丛丘丂丑东丈丏
	{
		internal get { } //Length: 143
	}

	internal float 丂丁上丕下丝不业上
	{
		internal get { } //Length: 162
	}

	internal float 丂不丟丞丄七丝不丛
	{
		internal get { } //Length: 778
	}

	private bool 丂专丌与下三丁不专
	{
		private get { } //Length: 47
	}

	internal Vector2 丂丕丈上上与不丟且
	{
		internal get { } //Length: 944
	}

	internal Transform[] 丂丕丞丝丐丒三丌业
	{
		internal get { } //Length: 140
	}

	internal GunBonesRotatorController 七丛七上丑丘丛上上
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal bool 七丛与东且丞一丑丞
	{
		internal get { } //Length: 19
	}

	internal AudioClip 丄丂丁不丏万一丆丌
	{
		internal get { } //Length: 231
	}

	internal float 丄七上丌七丘丗丅丛
	{
		internal get { } //Length: 176
	}

	internal float 丄下七丝丗丞专三丄
	{
		internal get { } //Length: 162
	}

	private float 丄丌丌不丞丒丐丟与
	{
		private get { } //Length: 175
	}

	internal Player_move_c 丄丒七万专丄与丁丝
	{
		internal get { } //Length: 439
	}

	internal float 丄专丞丁丌丞专与丆
	{
		internal get { } //Length: 1233
	}

	private Vector2 丄东三丏丘丄下世七
	{
		private get { } //Length: 174
	}

	internal bool 丅七与丂东丕丁丄三
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal float 丅不丑东丅丒下万东
	{
		internal get { } //Length: 162
	}

	internal bool 丅丏丙丛业丆七七丐
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal GameObject 丅丙丛业丈丈下世世
	{
		internal get { } //Length: 140
	}

	internal bool 丅丟丕业丑世丁与丕
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal float 丆一业丌丒丏专丁丁
	{
		internal get { } //Length: 162
	}

	public bool 丆丄丄丏丂不丏丒七
	{
		 get { } //Length: 8
	}

	internal AudioClip 丆不丗丄不丄不业丗
	{
		internal get { } //Length: 287
	}

	internal Dictionary<Int32, Single> 丆丟丌丏丝丟丆丟业
	{
		internal get { } //Length: 30
	}

	private SkinnedMeshRenderer[] 万丁丕丅与丐业丘业
	{
		private get { } //Length: 99
	}

	internal GameObject 万专丙丙丄万丂丂丘
	{
		internal get { } //Length: 140
	}

	private float 万世丁专丝丆一上七
	{
		private get { } //Length: 816
	}

	internal GameObject 丈丈上丏丆丘东丑丈
	{
		internal get { } //Length: 180
	}

	private bool 丈丞丞丑丄且下丆七
	{
		private get { } //Length: 186
	}

	internal WeaponChargeShield 三一丒丞丒丝一专业
	{
		internal get { } //Length: 8
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"icon", "name", "description"})]
	internal static Dictionary<丟丐丐东三丙丏丛丗, ValueTuple`3<String, String, String>> 上丄丏丈丑三丑丏七
	{
		internal get { } //Length: 78
	}

	public float 上不丝东丑且不丏业
	{
		 get { } //Length: 189
	}

	internal bool 下一七丝丘丈东丌丒
	{
		internal get { } //Length: 8
	}

	internal string 下三万丝丘丏世三万
	{
		internal get { } //Length: 438
	}

	internal bool 下上丐七与丄丗丅丟
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal float 下下丄一丝下业专丘
	{
		internal get { } //Length: 32
	}

	internal Animation 下丝丕不东不不专丙
	{
		internal get { } //Length: 296
	}

	internal bool 丌七丗丅丂丙丞丂丈
	{
		internal get { } //Length: 341
	}

	internal bool 丌与万不世专东丛三
	{
		internal get { } //Length: 8
	}

	internal Texture 丌丏下下丁一七专七
	{
		internal get { } //Length: 143
	}

	public int 不丂东不七丄三业且
	{
		 get { } //Length: 35
	}

	internal ItemRecord 不丒丁丞且丝丈业七
	{
		internal get { } //Length: 142
	}

	public float 不丛下丁丝丝丅丝专
	{
		 get { } //Length: 247
	}

	internal AudioClip 与一东丝丛丏丛丙丐
	{
		internal get { } //Length: 287
	}

	internal static String[] 与丅丏丆且丈与丝东
	{
		internal get { } //Length: 604
	}

	internal float 与东三下丗丆丌下上
	{
		internal get { } //Length: 162
	}

	internal int 与丝东丐丌不专丁专
	{
		internal get { } //Length: 594
	}

	internal bool 丏万丕丆东丐下三三
	{
		internal get { } //Length: 171
	}

	public InnerWeaponPars 丏丑丒丒上三丌专丌
	{
		 get { } //Length: 399
	}

	private float 丏丙且丝丝丘东丐下
	{
		private get { } //Length: 162
	}

	internal bool 丐一业一上丅专丅丆
	{
		internal get { } //Length: 178
	}

	internal float 丐七丗世丟丏与丙世
	{
		internal get { } //Length: 392
	}

	internal bool 丐不下且丂三丌丂万
	{
		internal get { } //Length: 127
	}

	internal WeaponReloadEffect[] 丐且一三东丗丂东丕
	{
		internal get { } //Length: 8
	}

	internal int 丐丝丑丛丒上丅丁丟
	{
		internal get { } //Length: 144
	}

	internal bool 丑丁丏丆丝东且丅上
	{
		internal get { } //Length: 97
	}

	private float 丑丁丒丝一丘丙七丞
	{
		private get { } //Length: 278
	}

	internal AudioClip 丑与丝万丘丂业丟不
	{
		internal get { } //Length: 857
	}

	internal float 丑专丛三丌丛丝丑丕
	{
		internal get { } //Length: 162
	}

	internal float 丑丞丌丏丘丝下丅七
	{
		internal get { } //Length: 686
	}

	internal float 丑丟丌丂丟上丈专丄
	{
		internal get { } //Length: 405
	}

	internal AudioClip 丒一丗万丘丙业丆丘
	{
		internal get { } //Length: 143
	}

	internal float 丒丁与丆与丛丕丒三
	{
		internal get { } //Length: 949
	}

	internal string 丒七丒丁上丁丏世专
	{
		internal get { } //Length: 144
	}

	private float 丒万丄且丝丛专且丗
	{
		private get { } //Length: 289
	}

	private AudioClip 丒丑一丟丑不七三东
	{
		private get { } //Length: 143
	}

	internal float 专下上丐丑丕不丒与
	{
		internal get { } //Length: 162
	}

	internal bool 专丏丅万东丟丁丆丂
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal bool 专丏万丏丕业三丄丝
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal List<WeaponDeathEffect> 丗丄丒丄丏丕丆三丐
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal MinigunController 丗上万与专丘丗一丏
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	private float 丗丏专丞七不丏丟丐
	{
		private get { } //Length: 173
	}

	internal AudioClip 丗丛专与丕丏丒丝万
	{
		internal get { } //Length: 287
	}

	internal bool 且丄不丌丘东丙丁丆
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal AudioClip 且丟丕一丟丙万丘丝
	{
		internal get { } //Length: 143
	}

	public int 丕丁且丈一且丗东丞
	{
		 get { } //Length: 263
	}

	internal 丕上且丏丂世丌丈丈 丕上且丏丂世丌丈丈
	{
		internal get { } //Length: 194
	}

	internal float 丕丙业丌丛七且丐丆
	{
		internal get { } //Length: 1410
	}

	internal bool 丕丟丌下丐丛一丈丅
	{
		internal get { } //Length: 223
	}

	internal float 世丂丕丏一丞丗且丄
	{
		internal get { } //Length: 32
	}

	private Renderer[] 世丅上世丒丙丐丐丐
	{
		private get { } //Length: 99
	}

	internal bool 世丐不丐下丞丑丘不
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal AudioClip 世丗丄丒丛丒且专专
	{
		internal get { } //Length: 143
	}

	internal float 世业丑丐丄三一丌一
	{
		internal get { } //Length: 9
	}

	internal GameObject[] 丘东七不丂丄丟丛七
	{
		internal get { } //Length: 140
	}

	public float 丘丞万丛三不丄且上
	{
		 get { } //Length: 162
	}

	private float 丘丟丅丆丙丈丏丙丌
	{
		private get { } //Length: 79
	}

	internal Transform 丙万下丝丗专专丘上
	{
		internal get { } //Length: 143
	}

	private AudioClip 业丂丄与丕世一丙丅
	{
		private get { } //Length: 287
	}

	public float 业万业业七不丈丅业
	{
		 get { } //Length: 189
	}

	internal Transform 业丌丟丘丕丂丂世丛
	{
		internal get { } //Length: 222
	}

	public float 业东东下下一丑丝且
	{
		 get { } //Length: 165
	}

	internal AudioClip 丛丛丄业下丘下丙丏
	{
		internal get { } //Length: 143
	}

	internal AudioClip 东丑东且丂丏三丝业
	{
		internal get { } //Length: 143
	}

	internal bool 东丒东丄世世上丌丙
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal WeaponAnimParticleEffects 东丟丞丆且丑三丄东
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal float 丝丁丈万丐丕与丞丄
	{
		internal get { } //Length: 444
	}

	internal AudioClip 丝丙丕丄丙丛丙世三
	{
		internal get { } //Length: 143
	}

	private float 丞业丄且丑东丝丐下
	{
		private get { } //Length: 680
	}

	internal int 丟万东丈丕丙丈丟与
	{
		internal get { } //Length: 311
	}

	private static WeaponSounds() { }

	public WeaponSounds() { }

	private void Awake() { }

	public void FlamethrowerThroughParticlesSetPositions(List<Vector3> 丄丐丅丙业三丘丒一) { }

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

	public void SetNextHitCritAfterReloadCritical(bool 且三业与丅一丐丒丝) { }

	public void SetNextHitCritical(bool 且三业与丅一丐丒丝) { }

	private void Start() { }

	public void TrySetNextCritAfterReload() { }

	private void Update() { }

	internal static bool 一丁丂丘万上丞上丝(int 业丐丘丂丘丞东丘下) { }

	[CompilerGenerated]
	internal bool 一丑且业万丝七丁丂() { }

	[CompilerGenerated]
	internal bool 一丙丂丝丌世丗下业() { }

	private Renderer[] 一丝丏业丛不丛不丙() { }

	internal bool 一丞丑万东丕一丐七() { }

	internal AudioClip 丁丝丈专丏万丌丕丄() { }

	internal float 丁丞三上丄丕丗专丏() { }

	private bool 丁丟万丝丌世一不丛() { }

	internal float 丂丂丛丒丞且一丅且() { }

	private bool 丂与丄丄丕丏丙丏三() { }

	[CompilerGenerated]
	internal bool 丂丒丘下丕专丞丅万() { }

	[CompilerGenerated]
	internal List<WeaponDeathEffect> 七一丐丑丟丏万丙丞() { }

	internal Transform[] 七丅下丁与丕世丛且() { }

	[CompilerGenerated]
	private void 七丅丘丗丗丕东万下(WeaponAnimParticleEffects 丒丂丐丘丂三丅丐丕) { }

	internal float 七万七丌丒丅万丁七() { }

	internal AudioClip 七丒丌丛一丐丐丒上() { }

	internal 丕上且丏丂世丌丈丈 七世世三丒专与三丈() { }

	private void 七丛丝东丘一专三且() { }

	internal bool 七丞七丛丛丄丆业丐() { }

	internal WeaponReloadEffect[] 丄世与丝丏丗丅丁七() { }

	[CompilerGenerated]
	private void 丅丁丏东世丂不下不(bool 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 丅三专上丝且东丕一(GunBonesRotatorController 丒丂丐丘丂三丅丐丕) { }

	internal Dictionary<Int32, Single> 丅丒丏三东丝丘丆丆() { }

	[CompilerGenerated]
	internal bool 丆下丑丝丏丄丒丌七() { }

	internal void 丆丏东丈与丅不丟丟() { }

	internal static void 丆专万丛三世丞且丈(int 业丐丘丂丘丞东丘下) { }

	internal bool 丆丘丟七丙业丞丏丙() { }

	internal Vector2 丆东不丒业丌丞丄且() { }

	internal Transform 丆丟专上丛丘丛一业() { }

	internal void 万一丝丟丛丒丗下不() { }

	private float 万东丌世丙上业丈丁() { }

	internal int 丈丗丁与东丛丕下与() { }

	internal bool 丈且丟万丛丒丝与专() { }

	internal GameObject[] 丈丝丁不丞丏丐丙丑() { }

	[CompilerGenerated]
	private void 三丄丗丞丁丘丙世世(bool 丒丂丐丘丂三丅丐丕) { }

	internal Texture 三丌丄丐一丝专丁丌() { }

	[CompilerGenerated]
	private void 三丘丈丘丈丛丅不丁(bool 丒丂丐丘丂三丅丐丕) { }

	internal string 上一一丗世丟东世丆() { }

	internal Player_move_c 上一业丐丆专专三丄() { }

	internal AudioClip 上丁丁丛三丒丐三丏() { }

	internal AudioClip 上丏世丌三与业且业() { }

	internal bool 上丕丈丕不丂丅三世() { }

	internal AudioClip 上丛上丌一丞上丌丄() { }

	internal static int 下丂丒丐七丙丒丆万(int 丄三东丂丘丅丅丄一) { }

	internal int 下丈丈丙丅三丄丞丛() { }

	private float 丌丄丐丂一丐丈丌丟() { }

	internal float 丌下上七业丙东丏丙() { }

	internal GameObject 丌世丅丏丑一丏专丆() { }

	[CompilerGenerated]
	private void 不一丆丞丞丈一丘一(bool 丒丂丐丘丂三丅丐丕) { }

	private float 不丄一丙专万下世丆() { }

	internal bool 不上丛丘丑世丗世下() { }

	internal bool 不丌丟丕丄丄专丅专() { }

	internal float 不丗丑不与丑万三东() { }

	private Vector2 不丞下不与丂七丟丄() { }

	internal static Dictionary<丟丐丐东三丙丏丛丗, ValueTuple`3<String, String, String>> 不丟丞不丝专业丒万() { }

	[CompilerGenerated]
	internal WeaponAnimParticleEffects 与万不丄三丒丟与业() { }

	internal void 与下丞丂三业丕丅上() { }

	internal void 与丒东丘专七世丂下(bool 一下丂三上丁一丄丑) { }

	[CompilerGenerated]
	private void 与且丘丘万丅东业丄(bool 丒丂丐丘丂三丅丐丕) { }

	internal AudioClip 丏专且丐丗丙丞丐丝() { }

	internal bool 丏丘上丐业丟且丏下() { }

	internal AudioClip 丐丁丞且丗丁丈东丅() { }

	[CompilerGenerated]
	private void 丐丅丄万丅业丗丝且(bool 丒丂丐丘丂三丅丐丕) { }

	internal bool 丐丈不不丂丗丙丝一() { }

	internal Transform 丐丈世丈丙七专三专() { }

	internal float 丐不七下丞丏世丗丑() { }

	internal void 丐丏不专丁丄丁丐三() { }

	private float 丐丏东一丈丐三丏丕() { }

	internal ItemRecord 丐丞丌一丛丙丞丘丑() { }

	internal void 丑丆丏丗三丄七丟不() { }

	[CompilerGenerated]
	internal bool 丑丏丙丙三丙丒丄丙() { }

	internal GameObject 丒丈丆七丅丞专上一() { }

	internal float 丒丐与上丙且业三丏() { }

	internal WeaponSecondTimeFireAction 丒丒丑丁一丌丁丄丆() { }

	private float 专丅丈东丒丘丐丘业() { }

	internal AudioClip 专丑丅专丈专丌丒业() { }

	internal float 专丑丑丞丗丑七丈丐(float 且丟丈丞七三专丁一 = 1, float 丌丛万且丅一不专丕 = 0, bool 且丆丄一丕丙世丛三 = false) { }

	[CompilerGenerated]
	internal bool 专丗丛不世业东丝丆() { }

	internal int 专丛丂丕丑丗丝丄一() { }

	internal string 丗丁与业丘业丐丛丗() { }

	internal AudioClip 丗不丗上丆且专丅丕() { }

	private float 丗丒丘丘丂与与七丆() { }

	internal bool 丗丙丁与丙世丌丐丛() { }

	[CompilerGenerated]
	internal bool 丗业下世一丌七丂丐() { }

	internal static void 且上不专世丂丙丙丘() { }

	private GameObject 且丏且丛三丌丌三丗(int 丄三东丂丘丅丅丄一) { }

	internal bool 且丐丛丏丏与三三专() { }

	private SkinnedMeshRenderer[] 且世下丒专上丞业一() { }

	private AudioClip 且业丄丄丌下专丆专() { }

	internal bool 且丞业丙七丑丂丌丏() { }

	internal static WeaponSounds 丕万不丏丘丗一丛不(string 丐业三三丛丙丗丁丟) { }

	[CompilerGenerated]
	private void 丕下东业丆业丅丛不(bool 丒丂丐丘丂三丅丐丕) { }

	internal float 丕不七不下丛丛世不() { }

	[CompilerGenerated]
	internal MinigunController 丕丗丑不丞丛丞万专() { }

	internal bool 丕世丈丏丌丂与丗丄() { }

	internal bool 世一丝与丙一丘丛丗() { }

	internal static void 世万丘丛东专一万丈(int 丗丘丄丄丁丘业丟丂) { }

	internal float 世丛七万丝丐丐丙丂() { }

	internal void 丘丙丁丏七丏丘丞三() { }

	internal AudioClip 丘丙丕上丆且丒丁上() { }

	internal float 丘丙世丝且专丘丘丟() { }

	internal bool 丘业丆丕丆丆丈东上() { }

	[CompilerGenerated]
	internal GunBonesRotatorController 丙丂丐丕与且三丑丙() { }

	internal WeaponChargeShield 丙丄与丂丒丑丏与一() { }

	internal float 丙丄丙且丞丌丏且丐() { }

	internal float 业丂丐下上丙丛丒丏() { }

	internal GameObject 业丑丝丁丟业万丝东() { }

	internal float 业专丛丟丅专下丒东() { }

	internal Animation 业且世丝丌不与丛东() { }

	internal WeaponDeathEffectCheatDeath 业世上上丘丕丝丒丑() { }

	internal float 业丘专万万下丙丝丁() { }

	internal List<GameObject> 业丙丕七不与丈丌丐() { }

	internal float 丛丁丅丈丙丒丝与丆() { }

	internal AudioClip 丛七专丆丏丁丗三丁() { }

	[CompilerGenerated]
	private void 丛丛丏丛一丗七丘丗(bool 丒丂丐丘丂三丅丐丕) { }

	internal AudioClip 东丄丐与与七业丏丁() { }

	internal void 东丈丘丙丏东丄丁丞() { }

	[CompilerGenerated]
	internal bool 东不丒丘丑七世丏丁() { }

	internal Transform 东不且丁上丑丛丈不() { }

	[CompilerGenerated]
	private void 东丑一东丕丌三丘丌(bool 丒丂丐丘丂三丅丐丕) { }

	internal void 东丕丅丟丞丐丌与世(bool 丟丕丝丏丏丞一世七) { }

	private float 东世东丙上丘丒丙业() { }

	internal float 东业丒丌与且一万丂() { }

	internal float 丝丅且业七丂专东丄() { }

	internal float 丝丆丈世丞丐丂且丝() { }

	private void 丝上丁丅七丗且丆丙() { }

	[CompilerGenerated]
	private void 丝丌业丄丒丙世丗丒(MinigunController 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal bool 丝丗丙丐丟丛丑丐丁() { }

	internal bool 丞丑丑丁丅专丒万丛() { }

	private AudioClip 丞丘且丏丆东丝丄不() { }

	internal float 丞丙且且一世不丌七() { }

	internal float 丞丟丞且业上专一丅() { }

	private float 丟三丞丛丅丅丛上与() { }

	internal static String[] 丟丑丑丗丗东丈万且() { }

	internal void 丟且专丞东丛与东丈(七丌万不七丕丌且丈 丌与丗丆丁下丈业三) { }

	internal bool 丟东与三三一丛丗丕(bool 丈七东专业丏三丗丘) { }

}
