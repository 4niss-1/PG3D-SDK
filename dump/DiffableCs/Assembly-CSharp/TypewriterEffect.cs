//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Typewriter Effect")]
[RequireComponent(typeof(UILabel))]
public class TypewriterEffect : MonoBehaviour
{
	private struct 丛丅丟与丈丕丒丐与
	{
		public int 丄三东丂丘丅丅丄一; //Field offset: 0x0
		public string 丁业丞万丌丄丘丕上; //Field offset: 0x8
		public float 丌丌丏丁一下丕丑业; //Field offset: 0x10

	}

	public static TypewriterEffect current; //Field offset: 0x0
	public int charsPerSecond; //Field offset: 0x20
	public float fadeInTime; //Field offset: 0x24
	public float delayOnPeriod; //Field offset: 0x28
	public float delayOnNewLine; //Field offset: 0x2C
	public UIScrollView scrollView; //Field offset: 0x30
	public bool keepFullDimensions; //Field offset: 0x38
	public List<EventDelegate> onFinished; //Field offset: 0x40
	private UILabel 且万丏丄丅丆丁丄不; //Field offset: 0x48
	private string 上丘与丛世丐专下下; //Field offset: 0x50
	private int 世与丈专丕七丁丘丑; //Field offset: 0x58
	private float 丟业丝七与丝且丙丒; //Field offset: 0x5C
	private bool 业东丐万丙且万丑丆; //Field offset: 0x60
	private bool 上丗丏专丌业丟专丞; //Field offset: 0x61
	private 丆不丆丐丈世丕东丏<丛丅丟与丈丕丒丐与> 三与丘世不丆丂丂世; //Field offset: 0x68

	public bool 世丙丑丆丅丌万丟下
	{
		 get { } //Length: 5
	}

	public TypewriterEffect() { }

	public void Finish() { }

	public bool get_isActive() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void ResetToBeginning() { }

	private void Update() { }

}
