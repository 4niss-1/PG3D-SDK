//Type is in global namespace

public class PetInfo
{
	public enum 丏丌丁万丞且丗丝专
	{
		Ground = 0,
		Flying = 1,
	}

	public enum 丏丕下丘丕丆与丄世
	{
		Healing = 0,
		Flamethrower = 1,
		Poison = 2,
	}

	public enum 东业丛丛不上丐丈与
	{
		Durability = 0,
		Attack = 1,
		Cooldown = 2,
	}

	private 丝且世丝丐业丏丂丟 _indexContainer; //Field offset: 0x10
	public string AlternativeId; //Field offset: 0x18
	public float AnimationAttackMoment; //Field offset: 0x20
	public float AttackDistance; //Field offset: 0x24
	public float AttackStopDistance; //Field offset: 0x28
	public 丏丌丁万丞且丗丝专 Behaviour; //Field offset: 0x2C
	public int criticalHitChance; //Field offset: 0x30
	public float criticalHitCoef; //Field offset: 0x34
	public int DamagePartsCount; //Field offset: 0x38
	public float disablerDuration; //Field offset: 0x3C
	public bool DoNotDropFromEgg; //Field offset: 0x40
	public List<且与且丌丅专专不丕> Effects; //Field offset: 0x48
	public float explosionDamageMultiplier; //Field offset: 0x50
	public float explosionDelay; //Field offset: 0x54
	public float explosionImpulse; //Field offset: 0x58
	public string explosionPrefabName; //Field offset: 0x60
	public float explosionRadius; //Field offset: 0x68
	public float HealDelaySecs; //Field offset: 0x6C
	public float HealPowerOwner; //Field offset: 0x70
	public float HealPowerSelf; //Field offset: 0x74
	public string Id; //Field offset: 0x78
	public string Lkey; //Field offset: 0x80
	private Vector3 m_positionInBanners; //Field offset: 0x88
	private Vector3 m_rotationInBanners; //Field offset: 0x94
	public float MaxToOwnerDistance; //Field offset: 0xA0
	public float MinToOwnerDistance; //Field offset: 0xA4
	public float OffenderDetectRange; //Field offset: 0xA8
	public List<上下上丐丆万三丞丙> Parameters; //Field offset: 0xB0
	public bool petDisablerExplode; //Field offset: 0xB8
	public bool petExplode; //Field offset: 0xB9
	public int poisonCount; //Field offset: 0xBC
	public float poisonDamagePercent; //Field offset: 0xC0
	public bool poisonEnabled; //Field offset: 0xC4
	public float poisonTime; //Field offset: 0xC8
	[SerializeField]
	public 且丝世丝丑丄下东丑 poisonType; //Field offset: 0xCC
	[SerializeField]
	public ItemRarity Rarity; //Field offset: 0xD0
	public float TargetDetectRange; //Field offset: 0xD4
	public float ragdollImpulse; //Field offset: 0xD8
	public float VampiricDamageMultiplier; //Field offset: 0xDC
	public bool slowdownTargets; //Field offset: 0xE0
	public float slowdownCoef; //Field offset: 0xE4
	public float slowdownTime; //Field offset: 0xE8
	public float ToTargetTeleportDistance; //Field offset: 0xEC
	public bool UsePartialDamage; //Field offset: 0xF0
	public bool radiusDamage; //Field offset: 0xF1
	public float radiusDamageRadius; //Field offset: 0xF4
	public Vector3 PositionInBanners; //Field offset: 0xF8
	public Vector3 RotationInBanners; //Field offset: 0x104
	public bool damageBoostBuff; //Field offset: 0x110
	public float damageBoostRadius; //Field offset: 0x114
	public float damageBoostMultiplier; //Field offset: 0x118
	public float damageBoostBuffTime; //Field offset: 0x11C

	internal float Attack
	{
		 get { } //Length: 294
	}

	internal float Cashback
	{
		 get { } //Length: 85
	}

	public int CurrentLevel
	{
		 get { } //Length: 413
	}

	internal float HP
	{
		 get { } //Length: 294
	}

	public int Index
	{
		 get { } //Length: 11
		 set { } //Length: 30
	}

	internal float RespawnTime
	{
		 get { } //Length: 77
	}

	internal float SpeedModif
	{
		 get { } //Length: 77
	}

	public PetInfo() { }

	internal float get_Attack() { }

	internal float get_Cashback() { }

	public int get_CurrentLevel() { }

	internal float get_HP() { }

	public int get_Index() { }

	internal float get_RespawnTime() { }

	internal float get_SpeedModif() { }

	public void set_Index(int 丁丗世下七丒丑丏丒) { }

	internal string 与丑丗业三一三丌世() { }

	internal static ValueTuple<Vector3, Vector3> 丐上上七万东丐丌世(PetInfo 且丄丆东丏三三丘丁, Vector3 且与丗丂丄万丝丈丙) { }

	internal static string 东丛丗丈业七丄丟丑(string 与丂世丄丙不一丗下) { }

}
