//Type is in global namespace

public class PlayGadgetSFX : MonoBehaviour
{
	internal enum 丁丘丘丏三东世丒东 : int
	{
		noParticles = 0,
		noSpriteSfx = 1,
		both = 2,
		doNothing = 3,
	}

	public 丁丘丘丏三东世丒东 ifLowDevice; //Field offset: 0x20
	public float time; //Field offset: 0x24
	public AnimationCurve alphaChange; //Field offset: 0x28
	public UIWidget sfxSpriteContainer; //Field offset: 0x30
	public GameObject[] particles; //Field offset: 0x38
	private UILabel 丟丌东业丙丌不丅丗; //Field offset: 0x40
	private float 且丞丅业下下世丛丆; //Field offset: 0x48
	private bool 丏丈丌丘丛丏丘专且; //Field offset: 0x4C
	private bool 业东七丝丁丟万三丄; //Field offset: 0x4D
	private bool 一专不丅丏丛丘丅与; //Field offset: 0x4E
	private bool 东丟丐东不业且三丒; //Field offset: 0x4F
	private float 丞丕世丅三丘不业丄; //Field offset: 0x50
	public ParticleSystemRenderer[] particleRenderers; //Field offset: 0x58
	[Header("Включается для проигрывания анимации")]
	public GameObject sfx; //Field offset: 0x60

	public bool 且丂丏丗世丄丗下丞
	{
		 get { } //Length: 5
	}

	public PlayGadgetSFX() { }

	private void Awake() { }

	public bool get_IsPlaying() { }

	public void Play() { }

	public void Play(float 丅丈丄一万业丟丆丁) { }

	public void Play(bool 丂丁丁丙万丅丟丄丈) { }

	private void Start() { }

	public void Stop() { }

	private void Update() { }

	internal void 业业丈一丐丞丁下丒(string 丁业丞万丌丄丘丕上) { }

}
