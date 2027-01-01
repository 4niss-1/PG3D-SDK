//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Field of View")]
[RequireComponent(typeof(Camera))]
public class TweenFOV : UITweener
{
	public float from; //Field offset: 0x80
	public float to; //Field offset: 0x84
	private Camera 专丂丕丕丁专一上东; //Field offset: 0x88

	public float 丁丗世下七丒丑丏丒
	{
		 get { } //Length: 35
		 set { } //Length: 52
	}

	[Obsolete("Use 'value' instead")]
	public float 丐丕丕业业东丈丈一
	{
		 get { } //Length: 35
		 set { } //Length: 52
	}

	public Camera 丗丛丕丁丅丞丐一业
	{
		 get { } //Length: 153
	}

	public TweenFOV() { }

	public static TweenFOV Begin(GameObject 七丙丛丕丘七且丒不, float 不丅七丞与丕丘丙丐, float 下丛丏且丒丕丄丒丕) { }

	public Camera get_cachedCamera() { }

	public float get_fov() { }

	public float get_value() { }

	public void set_fov(float 丁丗世下七丒丑丏丒) { }

	public void set_value(float 丁丗世下七丒丑丏丒) { }

	[ContextMenu("Set 'To' to current value")]
	public override void SetEndToCurrentValue() { }

	[ContextMenu("Set 'From' to current value")]
	public override void SetStartToCurrentValue() { }

	protected override void 一丈丘一丛丆且下丄(float 世且下丗丈丟丛丆丘, bool 丏丛丏不下丗丒丂与) { }

	private void 丄业业丌下丆丐上七() { }

	private void 丅与丕丅与丛丞丙一() { }

}
