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
	private Animation 丏丄丆下万丑丁丟丗; //Field offset: 0x38
	private 东丂丁丏专且上丙与 上一丁丙上上丕丐下; //Field offset: 0x40
	private 东丂丁丏专且上丙与 丕下丂专丂丈上七丟; //Field offset: 0x44
	private bool 丆不丞丒丄丕东万且; //Field offset: 0x48
	private Animator 且丌不丒丘且万丝丌; //Field offset: 0x50
	private string 东丐丗七丕丞丄业七; //Field offset: 0x58

	public bool 丏丈丌丘丛丏丘专且
	{
		 get { } //Length: 730
	}

	private float 丑丑七三丂丞丗丝丙
	{
		private get { } //Length: 126
	}

	public ActiveAnimation() { }

	public void Finish() { }

	public bool get_isPlaying() { }

	public static ActiveAnimation Play(Animation 丆丂专丈丂丗丗丘丂, string 丌丕丁丒不丁一丕上, 东丂丁丏专且上丙与 三与丙丘丕上丝业丅, 七丑上一丞业丅丏丆 三丘丘丅丙丈三丆不, 三与丗丗丅且万一丞 丁丗丙三一下丗丗丗) { }

	public static ActiveAnimation Play(Animation 丆丂专丈丂丗丗丘丂, string 丌丕丁丒不丁一丕上, 东丂丁丏专且上丙与 三与丙丘丕上丝业丅) { }

	public static ActiveAnimation Play(Animation 丆丂专丈丂丗丗丘丂, 东丂丁丏专且上丙与 三与丙丘丕上丝业丅) { }

	public static ActiveAnimation Play(Animator 丆丂专丈丂丗丗丘丂, string 丌丕丁丒不丁一丕上, 东丂丁丏专且上丙与 三与丙丘丕上丝业丅, 七丑上一丞业丅丏丆 三丘丘丅丙丈三丆不, 三与丗丗丅且万一丞 丁丗丙三一下丗丗丗) { }

	public void Reset() { }

	private void Start() { }

	private void Update() { }

	private float 丅七丞不丏丄专丑三() { }

	private void 业丌上与丆东丒丅丌(string 丌丕丁丒不丁一丕上, 东丂丁丏专且上丙与 三与丙丘丕上丝业丅) { }

}
