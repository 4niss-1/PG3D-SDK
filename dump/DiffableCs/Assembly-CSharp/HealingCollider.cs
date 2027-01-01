//Type is in global namespace

public class HealingCollider : MonoBehaviour
{
	public enum 丆丄丏丝业丙万丗七
	{
		None = 0,
		Health = 1,
		Ammo = 2,
		Armor = 3,
	}

	[SerializeField]
	private List<丆丄丏丝业丙万丗七> _listBuffType; //Field offset: 0x20
	public float deltaTime; //Field offset: 0x28
	[Header("настройка для хила или армора указывать от 0 до 1")]
	[SerializeField]
	private float regenerationPercent; //Field offset: 0x2C
	[SerializeField]
	private int ownerCommand; //Field offset: 0x30
	private float 丁丞丕业丒上不丂丌; //Field offset: 0x34
	private bool 丟一业上丆丙丈上丁; //Field offset: 0x38
	[SerializeField]
	private AudioClip _clip; //Field offset: 0x40
	private BoxCollider 丈丒丘丒且且东一业; //Field offset: 0x48
	private BoxIsInside 与上丗丛丝丈丗丂东; //Field offset: 0x50
	private BoxCollider 丐上万丁东且丝且丞; //Field offset: 0x58

	public HealingCollider() { }

	private void Awake() { }

	public void RegisterPlayer() { }

	public void UnregisterPlayer() { }

	private void Update() { }

	private void 丁丏丄丏丕丄丆丁三() { }

	private void 上丌世与三丒丌丆丏() { }

	private void 丙丛三七世丄世且一() { }

}
