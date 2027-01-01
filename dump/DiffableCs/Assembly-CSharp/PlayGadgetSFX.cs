//Type is in global namespace

public class PlayGadgetSFX : MonoBehaviour
{
	public enum 丝丌业上下且专丗业
	{
		noParticles = 0,
		noSpriteSfx = 1,
		both = 2,
		doNothing = 3,
	}

	public 丝丌业上下且专丗业 ifLowDevice; //Field offset: 0x20
	public float time; //Field offset: 0x24
	public AnimationCurve alphaChange; //Field offset: 0x28
	public UIWidget sfxSpriteContainer; //Field offset: 0x30
	public GameObject[] particles; //Field offset: 0x38
	private UILabel 丟与丄丕丐丅东丌丏; //Field offset: 0x40
	private float 且三丘下世业专丞丕; //Field offset: 0x48
	private bool 丐丐东丐丐丂不丈丑; //Field offset: 0x4C
	private bool 不丕丞业丁丛丅丕世; //Field offset: 0x4D
	private bool 丂丙业丑丒丑丙丒丗; //Field offset: 0x4E
	private bool 丞丑上丙丙丂丕丈丂; //Field offset: 0x4F
	private float 丆上专上丄专丁丏丈; //Field offset: 0x50
	public ParticleSystemRenderer[] particleRenderers; //Field offset: 0x58
	[Header("Включается для проигрывания анимации")]
	public GameObject sfx; //Field offset: 0x60

	public bool 丑不一丘世丗丏丆丄
	{
		 get { } //Length: 5
	}

	public PlayGadgetSFX() { }

	private void Awake() { }

	public bool get_IsPlaying() { }

	public void Play() { }

	public void Play(float 丂丘专不丄丂丞丂东) { }

	public void Play(bool 不一丈三七丞丗丄丌) { }

	private void Start() { }

	public void Stop() { }

	private void Update() { }

	internal void 丟丅丏下不丈丆丌丁(string 丄七丏丝万万丈三且) { }

}
