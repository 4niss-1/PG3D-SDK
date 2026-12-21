//Type is in global namespace

public abstract class UITweener : MonoBehaviour
{
	internal enum 专下万丐丂上丆丗不 : int
	{
		Linear = 0,
		EaseIn = 1,
		EaseOut = 2,
		EaseInOut = 3,
		BounceIn = 4,
		BounceOut = 5,
	}

	internal enum 丙东一七丐丘与东专 : int
	{
		Once = 0,
		Loop = 1,
		PingPong = 2,
	}

	public static UITweener current; //Field offset: 0x0
	[HideInInspector]
	public 专下万丐丂上丆丗不 method; //Field offset: 0x20
	[HideInInspector]
	public 丙东一七丐丘与东专 style; //Field offset: 0x24
	[HideInInspector]
	public AnimationCurve animationCurve; //Field offset: 0x28
	[HideInInspector]
	public bool ignoreTimeScale; //Field offset: 0x30
	[HideInInspector]
	public float delay; //Field offset: 0x34
	[HideInInspector]
	public float duration; //Field offset: 0x38
	[HideInInspector]
	public bool steeperCurves; //Field offset: 0x3C
	[HideInInspector]
	public int tweenGroup; //Field offset: 0x40
	[HideInInspector]
	public List<EventDelegate> onFinished; //Field offset: 0x48
	[HideInInspector]
	public GameObject eventReceiver; //Field offset: 0x50
	[HideInInspector]
	public string callWhenFinished; //Field offset: 0x58
	private bool 丒专丝不世丞业丐万; //Field offset: 0x60
	private float 上且上丝专三不丈丌; //Field offset: 0x64
	private float 七专丘丈丑丐丐丌丄; //Field offset: 0x68
	private float 东丅丑丈下丌丆丕东; //Field offset: 0x6C
	private float 丛丂丞上一丒与世业; //Field offset: 0x70
	private List<EventDelegate> 下丘一丕下与专业专; //Field offset: 0x78

	public 东丂丁丏专且上丙与 下丅下丘业丞上丆七
	{
		 get { } //Length: 109
	}

	public float 丛丝东丏三且七丛丕
	{
		 get { } //Length: 6
		 set { } //Length: 33
	}

	public float 丞与专不丆丏丟丝丁
	{
		 get { } //Length: 101
	}

	protected UITweener() { }

	public void AddOnFinished(EventDelegate 丛业丏丝东与丟丅丆) { }

	public void AddOnFinished(专不业丘万万下丅丕 丛业丏丝东与丟丅丆) { }

	public static T Begin(GameObject 东丂东下丂与下丂与, float 上丆丈丗且丝丙丞七) { }

	public float get_amountPerDelta() { }

	public 东丂丁丏专且上丙与 get_direction() { }

	public float get_tweenFactor() { }

	private void OnDisable() { }

	public void Play(bool 上丗丌万一且丘丝丈) { }

	[Obsolete("Use PlayForward() instead")]
	public void Play() { }

	public void PlayForward() { }

	public void PlayReverse() { }

	public void RemoveOnFinished(EventDelegate 丛业丏丝东与丟丅丆) { }

	private void Reset() { }

	public void ResetToBeginning() { }

	public override void ResetToEnd() { }

	public override void ResetToStert() { }

	public void Sample(float 丄与丈丘丘东丌丆丌, bool 丌丐不专业丄丞丁与) { }

	public void set_tweenFactor(float 丒丂丐丘丂三丅丐丕) { }

	public override void SetEndToCurrentValue() { }

	public void SetOnFinished(EventDelegate 丛业丏丝东与丟丅丆) { }

	public void SetOnFinished(专不业丘万万下丅丕 丛业丏丝东与丟丅丆) { }

	public override void SetStartToCurrentValue() { }

	protected override void Start() { }

	public void Toggle() { }

	private void Update() { }

	protected abstract void 上下丞东丆丒丒丄三(float 丄与丈丘丘东丌丆丌, bool 丌丐不专业丄丞丁与) { }

	private float 且丛业丈不丘东东不(float 东万丝丗东丏七丅丆) { }

}
