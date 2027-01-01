//Type is in global namespace

internal class RocketSettings : PGBehaviour
{
	public enum 且三丆专丘万丕上丐
	{
		Rocket = 0,
		Grenade = 1,
		Bullet = 2,
		MegaBullet = 3,
		Autoaim = 4,
		Bomb = 5,
		AutoaimBullet = 6,
		Ball = 7,
		GravityRocket = 8,
		Lightning = 9,
		AutoTarget = 10,
		StickyBomb = 11,
		Ghost = 12,
		ChargeRocket = 13,
		ToxicBomb = 14,
		GrenadeBouncing = 15,
		SingularityGrenade = 16,
		NuclearGrenade = 17,
		StickyMine = 18,
		Molotov = 19,
		Drone = 20,
		FakeBonus = 21,
		BlackMark = 22,
		Firework = 23,
		HomingGrenade = 24,
		SlowdownGrenade = 25,
		ControlledByJoystick = 26,
		ChargeSingularity = 27,
		ClusterBomb = 28,
		Spinner = 29,
		BionicShield = 30,
		Boomerang = 31,
		Plague = 32,
		PortalGrenade = 33,
		ClusterGrenadeBouncing = 34,
		SingularityHolePositiveBuff = 35,
		PierceGrenade = 36,
		BarrierAggressionBullet = 37,
	}

	[Header("General settings")]
	public 且三丆专丘万丕上丐 typeFly; //Field offset: 0x50
	public 丈且丙丄下世丄世七 typeDead; //Field offset: 0x54
	[SerializeField]
	internal 七丙丗专丂丆丙专丗 typeKilsIconChat; //Field offset: 0x58
	public float lifeTime; //Field offset: 0x5C
	[SerializeField]
	internal bool rayToTarget; //Field offset: 0x60
	[SerializeField]
	private float startForce; //Field offset: 0x64
	[SerializeField]
	internal string explosionName; //Field offset: 0x68
	[SerializeField]
	internal string explosionWallName; //Field offset: 0x70
	internal float 万丌丝丄丏丘丙业不; //Field offset: 0x78
	[SerializeField]
	public float ghostNextTartgetDamageMultipler; //Field offset: 0x7C
	public bool useGravity; //Field offset: 0x80
	public bool velocityBasedRotation; //Field offset: 0x81
	public bool spiralTrajectory; //Field offset: 0x82
	public bool isHarpoonProjectile; //Field offset: 0x83
	public bool isAreaDamage; //Field offset: 0x84
	public float areaSelfDamageMultiplier; //Field offset: 0x88
	public bool areaInstantFirstHit; //Field offset: 0x8C
	public bool isPoisonAreaDamage; //Field offset: 0x8D
	public bool dontDoSelfDamage; //Field offset: 0x8E
	public bool throughWalls; //Field offset: 0x8F
	[Header("Particles")]
	public GameObject flyParticle; //Field offset: 0x90
	public TrailRenderer trail; //Field offset: 0x98
	public Rotator droneRotator; //Field offset: 0xA0
	public GameObject droneParticle; //Field offset: 0xA8
	public GameObject[] smokeEffects; //Field offset: 0xB0
	public ParticleSystem[] throughEnemiesParticle; //Field offset: 0xB8
	[Header("Size detect collider")]
	[Tooltip("Зона детекта. При включённом useSeparateTargetsCollider — только статичное окружение (стены, элементы карты), иначе — всё")]
	public Vector3 sizeBoxCollider; //Field offset: 0xC0
	public Vector3 centerBoxCollider; //Field offset: 0xCC
	[Tooltip("Раздельный детект: цели (игроки, боты, петы, турели, разрушаемое) — по Targets-боксу, статичное окружение — по sizeBoxCollider")]
	public bool useSeparateTargetsCollider; //Field offset: 0xD8
	[Tooltip("Зона детекта целей. (-1,-1,-1) = не инициализировано, при включении флага заполняется значениями sizeBoxCollider")]
	public Vector3 sizeBoxColliderTargets; //Field offset: 0xDC
	public Vector3 centerBoxColliderTargets; //Field offset: 0xE8
	[SerializeField]
	private bool dynamicCollisionCollider; //Field offset: 0xF4
	[Header("For Chainlight mine")]
	public bool isChainLightMine; //Field offset: 0xF5
	public float chainlightMineDamage; //Field offset: 0xF8
	public float chainlightMineRadius; //Field offset: 0xFC
	[Header("For AutoTarget, Autoaim")]
	public float autoRocketForce; //Field offset: 0x100
	[Header("For AutoTarget, ToxicBomb")]
	public float raduisDetectTarget; //Field offset: 0x104
	[Header("For AutoTarget, StickyBomb, ToxicBomb")]
	public float toxicHitTime; //Field offset: 0x108
	public float toxicDamageMultiplier; //Field offset: 0x10C
	[Header("For StickyBomb, ToxicBomb")]
	public bool isDamageExplosionToxicBomb; //Field offset: 0x110
	public 七丙丗专丂丆丙专丗 tickDamageTypeForToxicBomb; //Field offset: 0x114
	public GameObject stickedParticle; //Field offset: 0x118
	public float stickyDetectRadiusMultiplier; //Field offset: 0x120
	[Header("For Lightning")]
	public int countJumpLightning; //Field offset: 0x124
	public float raduisDetectTargetLightning; //Field offset: 0x128
	public float[] lightningDamageMultipliers; //Field offset: 0x130
	public string explosionNameLightning; //Field offset: 0x138
	public bool sequentialLightningChain; //Field offset: 0x140
	[Header("For charge weapon")]
	public float chargeScaleMin; //Field offset: 0x144
	public float chargeScaleMax; //Field offset: 0x148
	[Range(0.01, 1)]
	[SerializeField]
	internal float chargeMinSartForceModifire; //Field offset: 0x14C
	[Header("For controlled by joystick")]
	public Transform cameraPoint; //Field offset: 0x150
	[Header("For charge singularity weapon")]
	public string singularityName; //Field offset: 0x158
	[Header("For cluster bomb")]
	public int clustersCount; //Field offset: 0x160
	public int clustersRocketNum; //Field offset: 0x164
	public float clusterBombsRadiusAppearance; //Field offset: 0x168
	public float clustersDamageMultipier; //Field offset: 0x16C
	public float clustersRadiusDamage; //Field offset: 0x170
	public float minYScatter; //Field offset: 0x174
	public float maxYScatter; //Field offset: 0x178
	[Header("For spiral trajectory")]
	public bool spiralRandomStartAngle; //Field offset: 0x17C
	public float spiralLateralSpeed; //Field offset: 0x180
	public float spiralAngularSpeed; //Field offset: 0x184
	[Header("Ricochet")]
	public bool isRickochet; //Field offset: 0x188
	public int rickochetsCount; //Field offset: 0x18C
	public AudioSource ricochetAudio; //Field offset: 0x190
	public ParticleSystem ricochetParticles; //Field offset: 0x198
	[Header("Time Damage")]
	public bool timeDamage; //Field offset: 0x1A0
	public float timeDamageDuration; //Field offset: 0x1A4
	public float timeDamageMultiplier; //Field offset: 0x1A8
	public int timeDamageTicks; //Field offset: 0x1AC
	public float timeDamageRadius; //Field offset: 0x1B0
	public float timeDamageRadiusToOwnerMultiplier; //Field offset: 0x1B4
	public bool noStraightDamage; //Field offset: 0x1B8
	[Header("GradualExplosions")]
	public bool GradualExplosions; //Field offset: 0x1B9
	public float gradualFlyDistance; //Field offset: 0x1BC
	public int gradualExplosionsCount; //Field offset: 0x1C0
	[Header("Auto Homing")]
	public float autoHomingAngle; //Field offset: 0x1C4
	[Header("Dot Effects")]
	public bool isPoisoning; //Field offset: 0x1C8
	public int poisonCount; //Field offset: 0x1CC
	public float poisonDamageMultiplier; //Field offset: 0x1D0
	public float poisonTime; //Field offset: 0x1D4
	[SerializeField]
	internal 且丝世丝丑丄下东丑 poisonType; //Field offset: 0x1D8
	[SerializeField]
	internal bool isIgnoreIgnoreDamage; //Field offset: 0x1DC
	[Header("Plague")]
	public float plagueMineTime; //Field offset: 0x1E0
	public float plagueMineDamageRadiusDetect; //Field offset: 0x1E4
	public float plagueMineDamageRadius; //Field offset: 0x1E8
	public float plagueMineDamageMultiplier; //Field offset: 0x1EC
	public int plagueRocketNum; //Field offset: 0x1F0
	public float plagueRocketDamageRadius; //Field offset: 0x1F4
	public float plagueRocketDamageMultiplier; //Field offset: 0x1F8
	[Header("Boomerang")]
	public float boomerangDistance; //Field offset: 0x1FC
	public bool rotateRocketAfterReturn; //Field offset: 0x200
	public bool boomerangUseTrail; //Field offset: 0x201
	public bool useShootReturn; //Field offset: 0x202
	[Header("Random Start Life")]
	public bool useRandomLifeTime; //Field offset: 0x203
	public float minLifeTime; //Field offset: 0x204
	public float maxLifeTime; //Field offset: 0x208
	public float stepRandomLifeTime; //Field offset: 0x20C
	[Header("BFG settings")]
	public bool isBFG; //Field offset: 0x210
	public float bfgRadius; //Field offset: 0x214
	public float bfgPlayerDamageMultiplier; //Field offset: 0x218
	public float bfgMobDamageMultiplier; //Field offset: 0x21C
	public float bfgLightningTimeLife; //Field offset: 0x220
	public AudioSource bfgLightningAudio; //Field offset: 0x228
	public BFGLightning[] bfgLightnings; //Field offset: 0x230
	[Header("Portal Grenade")]
	public bool IsPortalGrenadeDamage; //Field offset: 0x238
	private float 世丁丗丝丈三丙业不; //Field offset: 0x23C
	private Vector3 丄丄三一且业七三丝; //Field offset: 0x240
	private Vector3 业世丝三七业丛且丝; //Field offset: 0x24C
	private Vector3 丟不与丕七东七专丄; //Field offset: 0x258
	private Vector3 丁丙丈丁世上东丝不; //Field offset: 0x264
	private Vector3 丌业丏七与丒丝不丏; //Field offset: 0x270
	private Vector3 一丛上丂丟丟丂丒丕; //Field offset: 0x27C
	private Vector3 丅丌一丘三丈万丏七; //Field offset: 0x288
	private Vector3 世丘业丒业丌丒丞东; //Field offset: 0x294
	private float 上不丛不万世丛世业; //Field offset: 0x2A0
	[SerializeField]
	[Tooltip("Взрыв с точки телепортации")]
	internal string explosionPortalGrenadeName; //Field offset: 0x2A8
	[Header("Change direction to aim point after hit")]
	public bool changeDirectionAfterHit; //Field offset: 0x2B0
	private GrenadeTrigger 丈万丞丐丆七丈与丁; //Field offset: 0x2B8
	[Header("Pierce Greanade")]
	[SerializeField]
	internal float MaxWallPenetrationThickness; //Field offset: 0x2C0
	[SerializeField]
	internal string ThroughWallStartExplosionName; //Field offset: 0x2C8
	[SerializeField]
	internal string ThroughWallEndExplosionName; //Field offset: 0x2D0
	private Rocket 东丙丏丝丅万丅专丈; //Field offset: 0x2D8

	internal bool 一丟下丈丝丕万丘下
	{
		 get { } //Length: 56
	}

	internal Vector3 丈丗丛丅丝丒丑专丁
	{
		 get { } //Length: 148
	}

	internal float 三丗丛与丒丗专丈丙
	{
		 get { } //Length: 174
	}

	internal Vector3 上丁万丅丘下丒丄上
	{
		 get { } //Length: 148
	}

	internal Vector3 丐不丆丙丈丙丌丝丑
	{
		 get { } //Length: 101
	}

	internal Vector3 丐丑东东不万三与专
	{
		 get { } //Length: 81
	}

	internal float 丗且丅且丕世丅丏丌
	{
		 get { } //Length: 465
	}

	internal Vector3 且东三且丑丄万丂丒
	{
		 get { } //Length: 25
	}

	private bool 且丝上丈丒不丒世丕
	{
		 get { } //Length: 168
	}

	internal Vector3 丕三丛丅三且丂丗丌
	{
		 get { } //Length: 81
	}

	public bool 世业丝丝丝丝丗丐丕
	{
		 get { } //Length: 234
	}

	private Rocket 丘丟丗万丝丘万不丛
	{
		 get { } //Length: 266
	}

	internal Vector3 丝与丈丌一且丄一丆
	{
		 get { } //Length: 25
	}

	internal Vector3 丟丕丏丟上丂丆丒万
	{
		 get { } //Length: 101
	}

	public RocketSettings() { }

	private void Awake() { }

	public static float CalcVelocity(float 三丌丛丙业万丁不丒, float 一丈丄不东世下丑丂, float 丐三三三丑丄东丕业) { }

	private void FixedUpdate() { }

	public bool get_DynamicCollisionCollider() { }

	internal Vector3 丁七三七业丈丈丟丅() { }

	internal Vector3 七丙丗丗丛上东万丕() { }

	internal float 丅丏丂丐与丟七丟专() { }

	internal bool 万与世三丁下丑丒一() { }

	private bool 三丆丑一七丘丅专东() { }

	internal Vector3 三丙业丏丛且不丐丂() { }

	internal void 下东丛丅专丘丑丏丈() { }

	internal void 不丑丒三专且丞丟七(Vector3 下丁三一不丁丒丅东, Vector3 且丑丏丄丕丑丄丂一) { }

	internal void 不丕且丑丘东丌上与(GrenadeTrigger 丈万丞丐丆七丈与丁) { }

	internal Vector3 与丑上世一丟丁万丌() { }

	internal void 丐下且丄三丙丐丝世() { }

	private void 丑不三丅丞专丅丕丟() { }

	internal Vector3 世丄丛丙丒且丅丟一() { }

	internal Vector3 丛万丟丛丅专下业东() { }

	internal float 东与丛丁丁丗不丒七() { }

	private Rocket 丝丑且三丝丁一丝丆() { }

	internal Vector3 丞丏不丘丆上丈丝丐() { }

	internal Vector3 丟业东丞丆丏且且丞() { }

}
