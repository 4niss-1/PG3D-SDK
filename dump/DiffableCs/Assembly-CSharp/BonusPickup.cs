//Type is in global namespace

internal sealed class BonusPickup : PGBehaviour
{
	internal enum 丛一专丙世三且丏一 : int
	{
		Health100 = 0,
		Armor100 = 1,
		Ammo = 2,
		Health50 = 3,
		Armor50 = 4,
	}

	public float firstSpawnTime; //Field offset: 0x50
	public float respawnTime; //Field offset: 0x54
	private float 七丟七丄东丘丘丙不; //Field offset: 0x58
	[HideInInspector]
	public short myIndex; //Field offset: 0x5C
	private bool 七丝业丏丄一丈业丈; //Field offset: 0x5E
	private PhotonView 丙一丝丑下丑丞丈与; //Field offset: 0x60
	[HideInInspector]
	public bool isRespawning; //Field offset: 0x68
	[SerializeField]
	private Collider collider; //Field offset: 0x70
	[SerializeField]
	private GameObject meshObject; //Field offset: 0x78
	public 丛一专丙世三且丏一 myType; //Field offset: 0x80
	private AudioSource 丄与丞丑丐丁与专与; //Field offset: 0x88

	public BonusPickup() { }

	private void Awake() { }

	public byte GetSyncTimeLeftToRespawn() { }

	private void OnTriggerEnter(Collider 丑丙与与万不世丈三) { }

	public void PrepareObject(short 丄三东丂丘丅丅丄一) { }

	public void ResetState() { }

	public void SetSyncTimeLeftToRespawn(byte 丏丁丆一丌丆丄丈丗) { }

	private void Update() { }

	private void 上万丑丈丏丌丙不丐() { }

	private void 不丁丕丏丆且丒丗丙(Player_move_c 且丈丂下万专丆丅丅) { }

	private void 丒丏丕下世丝丆专丌() { }

	private void 丕丒上七万丈丅丗且() { }

	private void 丘丏七丒一丅丏丁丂(bool 丝丅丂丟与且丆丗丐) { }

	internal void 业丆一丐不与丕丄七() { }

}
