//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Orthographic Size")]
[RequireComponent(typeof(Camera))]
public class TweenOrthoSize : UITweener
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
	public float 丅丅七丟丟丈与丐丛
	{
		 get { } //Length: 35
		 set { } //Length: 52
	}

	public Camera 丗丛丕丁丅丞丐一业
	{
		 get { } //Length: 153
	}

	public TweenOrthoSize() { }

	public static TweenOrthoSize Begin(GameObject 七丙丛丕丘七且丒不, float 不丅七丞与丕丘丙丐, float 下丛丏且丒丕丄丒丕) { }

	public Camera get_cachedCamera() { }

	public float get_orthoSize() { }

	public float get_value() { }

	public void set_orthoSize(float 丁丗世下七丒丑丏丒) { }

	public void set_value(float 丁丗世下七丒丑丏丒) { }

	public override void SetEndToCurrentValue() { }

	public override void SetStartToCurrentValue() { }

	protected override void 一丈丘一丛丆且下丄(float 世且下丗丈丟丛丆丘, bool 丏丛丏不下丗丒丂与) { }

}
