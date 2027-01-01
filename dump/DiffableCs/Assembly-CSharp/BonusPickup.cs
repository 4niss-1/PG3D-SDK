//Type is in global namespace

internal sealed class BonusPickup : PGBehaviour
{
	public enum 专丝丐丞丛业三丘丛
	{
		Health100 = 0,
		Armor100 = 1,
		Ammo = 2,
		Health50 = 3,
		Armor50 = 4,
	}

	public float firstSpawnTime; //Field offset: 0x50
	public float respawnTime; //Field offset: 0x54
	private float 东与业丕专丅丂丂丒; //Field offset: 0x58
	[HideInInspector]
	public short myIndex; //Field offset: 0x5C
	private bool 业丅丈业丛丏丄不丑; //Field offset: 0x5E
	private PhotonView 丘丐丑丕丈丞丙且丆; //Field offset: 0x60
	[HideInInspector]
	public bool isRespawning; //Field offset: 0x68
	[SerializeField]
	private Collider collider; //Field offset: 0x70
	[SerializeField]
	private GameObject meshObject; //Field offset: 0x78
	public 专丝丐丞丛业三丘丛 myType; //Field offset: 0x80
	private AudioSource 上且丑丛三不东丂七; //Field offset: 0x88

	public BonusPickup() { }

	private void Awake() { }

	public byte GetSyncTimeLeftToRespawn() { }

	private void OnTriggerEnter(Collider 丆丘丒丘与丝丗丗万) { }

	public void PrepareObject(short 丒丐丑万丝丗七丕丑) { }

	public void ResetState() { }

	public void SetSyncTimeLeftToRespawn(byte 业丝丛丅东世丙与丘) { }

	private void Update() { }

	private void 丁丂一丂世丙丌业丆() { }

	private void 丌东业丝丙丙且与不(bool 不丑丘丒丘丈丗丗丐) { }

	internal void 世丟丈下与丝与且三() { }

	private void 丛三丞丈三丑丐与丄(Player_move_c 丘丂三丕与丛东一业) { }

	private void 丛上不丏丐丅且丝丄() { }

	private void 丝丏丁丙下且丄七丛() { }

}
