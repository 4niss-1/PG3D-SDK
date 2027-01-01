//Type is in global namespace

[AddComponentMenu("NGUI/Internal/Active Animation")]
public class ActiveAnimation : MonoBehaviour
{
	public static ActiveAnimation current; //Field offset: 0x0
	public List<EventDelegate> onFinished; //Field offset: 0x20
	[HideInInspector]
	public GameObject eventReceiver; //Field offset: 0x28
	[HideInInspector]
	public string callWhenFinished; //Field offset: 0x30
	private Animation 丅专丂七丆上丐万丁; //Field offset: 0x38
	private 丌丅丒七丏丙丁下丒 丞丅不丆丐丕与丛丛; //Field offset: 0x40
	private 丌丅丒七丏丙丁下丒 丗丐下丁丞世丐丞丄; //Field offset: 0x44
	private bool 丑东丌丆丙丗丕七三; //Field offset: 0x48
	private Animator 业丂与丒一丙世万丏; //Field offset: 0x50
	private string 丒丐丒丆丆丒丑不下; //Field offset: 0x58

	public bool 丐丐东丐丐丂不丈丑
	{
		 get { } //Length: 730
	}

	private float 丟万且东丁丕且丞七
	{
		 get { } //Length: 126
	}

	public ActiveAnimation() { }

	public void Finish() { }

	public bool get_isPlaying() { }

	public static ActiveAnimation Play(Animation 东与丁丈上下丑丄不, string 下丅丑丛丝下专且丟, 丌丅丒七丏丙丁下丒 丅七七万业业丌丑丑, 下丆丕万丐丈与东世 专丑上丂丘丄且且业, 万与专丐丒丐七不上 与东丏业东丂且丞丝) { }

	public static ActiveAnimation Play(Animation 东与丁丈上下丑丄不, string 下丅丑丛丝下专且丟, 丌丅丒七丏丙丁下丒 丅七七万业业丌丑丑) { }

	public static ActiveAnimation Play(Animation 东与丁丈上下丑丄不, 丌丅丒七丏丙丁下丒 丅七七万业业丌丑丑) { }

	public static ActiveAnimation Play(Animator 东与丁丈上下丑丄不, string 下丅丑丛丝下专且丟, 丌丅丒七丏丙丁下丒 丅七七万业业丌丑丑, 下丆丕万丐丈与东世 专丑上丂丘丄且且业, 万与专丐丒丐七不上 与东丏业东丂且丞丝) { }

	public void Reset() { }

	private void Start() { }

	private void Update() { }

	private float 上下丞丙丘东丑一专() { }

	private void 丞丛下丁丆丁三三丕(string 下丅丑丛丝下专且丟, 丌丅丒七丏丙丁下丒 丅七七万业业丌丑丑) { }

}
