//Type is in global namespace

public abstract class UITweener : MonoBehaviour
{
	public enum 丂丂丝丈丙东丆丛丘
	{
		Once = 0,
		Loop = 1,
		PingPong = 2,
	}

	public enum 丛丂不丝七丝三丗丕
	{
		Linear = 0,
		EaseIn = 1,
		EaseOut = 2,
		EaseInOut = 3,
		BounceIn = 4,
		BounceOut = 5,
	}

	public static UITweener current; //Field offset: 0x0
	[HideInInspector]
	public 丛丂不丝七丝三丗丕 method; //Field offset: 0x20
	[HideInInspector]
	public 丂丂丝丈丙东丆丛丘 style; //Field offset: 0x24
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
	private bool 一丐丟与丑三不下丂; //Field offset: 0x60
	private float 万丅一丕上丟且丛丛; //Field offset: 0x64
	private float 丟丌且丄丏丅业不不; //Field offset: 0x68
	private float 丛丘上丝东东丒丗丒; //Field offset: 0x6C
	private float 世丒东丑丄三丄业一; //Field offset: 0x70
	private List<EventDelegate> 与世一三上且下三丛; //Field offset: 0x78

	public float 丒丐丙丏丝且丌丙上
	{
		 get { } //Length: 6
		 set { } //Length: 33
	}

	public 丌丅丒七丏丙丁下丒 丛专丆丒三丒三丑上
	{
		 get { } //Length: 109
	}

	public float 丛丞丌业丟万丟丅东
	{
		 get { } //Length: 101
	}

	protected UITweener() { }

	public void AddOnFinished(EventDelegate 丂丛业丒专丂业七七) { }

	public void AddOnFinished(丞丙丆且丁东七丛七 丂丛业丒专丂业七七) { }

	public static T Begin(GameObject 七丙丛丕丘七且丒不, float 不丅七丞与丕丘丙丐) { }

	public float get_amountPerDelta() { }

	public 丌丅丒七丏丙丁下丒 get_direction() { }

	public float get_tweenFactor() { }

	private void OnDisable() { }

	public void Play(bool 丞丈专与专丄下一万) { }

	[Obsolete("Use PlayForward() instead")]
	public void Play() { }

	public void PlayForward() { }

	public void PlayReverse() { }

	public void RemoveOnFinished(EventDelegate 丂丛业丒专丂业七七) { }

	private void Reset() { }

	public void ResetToBeginning() { }

	public virtual void ResetToEnd() { }

	public virtual void ResetToStert() { }

	public void Sample(float 世且下丗丈丟丛丆丘, bool 丏丛丏不下丗丒丂与) { }

	public void set_tweenFactor(float 丁丗世下七丒丑丏丒) { }

	public virtual void SetEndToCurrentValue() { }

	public void SetOnFinished(EventDelegate 丂丛业丒专丂业七七) { }

	public void SetOnFinished(丞丙丆且丁东七丛七 丂丛业丒专丂业七七) { }

	public virtual void SetStartToCurrentValue() { }

	protected virtual void Start() { }

	public void Toggle() { }

	private void Update() { }

	protected abstract void 一丈丘一丛丆且下丄(float 世且下丗丈丟丛丆丘, bool 丏丛丏不下丗丒丂与) { }

	private float 与三丐东上世丁丗上(float 丝丁万丒七丄丈七丙) { }

}
