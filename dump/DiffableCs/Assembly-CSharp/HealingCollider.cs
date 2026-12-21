//Type is in global namespace

public class HealingCollider : MonoBehaviour
{
	internal enum 且上丘丒与丌丕丑丌 : int
	{
		None = 0,
		Health = 1,
		Ammo = 2,
		Armor = 3,
	}

	[SerializeField]
	private List<且上丘丒与丌丕丑丌> _listBuffType; //Field offset: 0x20
	public float deltaTime; //Field offset: 0x28
	[Header("настройка для хила или армора указывать от 0 до 1")]
	[SerializeField]
	private float regenerationPercent; //Field offset: 0x2C
	[SerializeField]
	private int ownerCommand; //Field offset: 0x30
	private float 不丌丝丐一万丅丘丄; //Field offset: 0x34
	private bool 且下丛丅丒专丐丈世; //Field offset: 0x38
	[SerializeField]
	private AudioClip _clip; //Field offset: 0x40
	private BoxCollider 业丈丈一丌丌丘三丑; //Field offset: 0x48
	private BoxIsInside 专丆丌丌不专丁专丆; //Field offset: 0x50
	private BoxCollider 万丑与丗万不不丐丕; //Field offset: 0x58

	public HealingCollider() { }

	private void Awake() { }

	public void RegisterPlayer() { }

	public void UnregisterPlayer() { }

	private void Update() { }

	private void 一丘丙且丞且丐丈专() { }

	private void 上丅丐且丒丅世丙东() { }

	private void 世且丞不上丑丛东丘() { }

}
