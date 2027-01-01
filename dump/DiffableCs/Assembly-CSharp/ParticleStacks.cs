//Type is in global namespace

public class ParticleStacks : MonoBehaviour
{
	public class NamedParticleStack
	{
		public string name; //Field offset: 0x10
		public ParticleStackController stack; //Field offset: 0x18

		public NamedParticleStack() { }

	}

	internal static ParticleStacks 丆丐丗丘与丒丟丛万; //Field offset: 0x0
	public ParticleStackController fireStack; //Field offset: 0x20
	public ParticleStackController lightningStack; //Field offset: 0x28
	public ParticleStackController charmStack; //Field offset: 0x30
	public HitStackController hitStack; //Field offset: 0x38
	public HitStackController poisonHitStack; //Field offset: 0x40
	public HitStackController resistStack; //Field offset: 0x48
	public HitStackController criticalHitStack; //Field offset: 0x50
	public HitStackController bleedHitStack; //Field offset: 0x58
	public HitStackController jumpDustStack; //Field offset: 0x60
	public HitStackController moduleResistStack; //Field offset: 0x68
	public GameObject dragonPrefab; //Field offset: 0x70
	public NamedParticleStack[] customStacks; //Field offset: 0x78
	private Dictionary<string, ParticleStackController> 专万丙世下丏世丈丌; //Field offset: 0x80

	public ParticleStacks() { }

	private void Awake() { }

	private void OnDestroy() { }

	internal ParticleStackController 东东一丛丑丙丞与丟(string 丐丆不丞丕东丂不一) { }

}
