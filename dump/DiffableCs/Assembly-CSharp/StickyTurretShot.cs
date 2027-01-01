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

	private void 丌丂丝丂丘上丛丘专(丙丁丒丆万丕丝丕丞 世一丆世丑丁丝丘丑, float 丄丕丏东专丏丆与丐, 丙丁丒丆万丕丝丕丞 世丈丈下丙丑丁世丂, string 上丐东不丟丒丕一丁) { }

	internal void 业丑丒丏丞丕不专不(Transform 世丐不世不东万丘丈, float 丄丕丏东专丏丆与丐, 丙丁丒丆万丕丝丕丞 世丈丈下丙丑丁世丂, string 上丐东不丟丒丕一丁, bool 丟丟丘丘专三丘一丁) { }

}
