//Type is in global namespace

internal sealed class StickyTurretShot : PGBehaviour
{
	[Header("Laser settings")]
	[SerializeField]
	private AudioClip shotClip; //Field offset: 0x50
	[SerializeField]
	private Transform shotPoint; //Field offset: 0x58
	[SerializeField]
	private GameObject[] gunFlashes; //Field offset: 0x60
	[SerializeField]
	private ParticleSystem gunParticle; //Field offset: 0x68
	[SerializeField]
	private string rayName; //Field offset: 0x70
	[SerializeField]
	private AudioSource audioSource; //Field offset: 0x78

	public StickyTurretShot() { }

	private void Awake() { }

	private void 丏上丄丒业丑丂丕丒(专东与丐丛丈丌丏丙 丈丑丙业上丘丗七万, float 丛下丈上且三七业丒, 专东与丐丛丈丌丏丙 丕丂丆丝七专丝丑丅, string 丌三丝丂丅丘丗丂丙) { }

	internal void 丒三丘丆丛一东专丐(Transform 丗丛与丝丂丟业上丗, float 丛下丈上且三七业丒, 专东与丐丛丈丌丏丙 丕丂丆丝七专丝丑丅, string 丌三丝丂丅丘丗丂丙, bool 专丗丆丈丏三丆丝丏) { }

}
