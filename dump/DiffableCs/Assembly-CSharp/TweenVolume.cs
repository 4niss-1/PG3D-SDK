//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Volume")]
[RequireComponent(typeof(AudioSource))]
public class TweenVolume : UITweener
{
	[Range(0, 1)]
	public float from; //Field offset: 0x80
	[Range(0, 1)]
	public float to; //Field offset: 0x84
	private AudioSource 三丕丑专丟丗三业七; //Field offset: 0x88

	public AudioSource 丁丒一丆七与丒丗丏
	{
		 get { } //Length: 364
	}

	public float 丁丗世下七丒丑丏丒
	{
		 get { } //Length: 140
		 set { } //Length: 144
	}

	[Obsolete("Use 'value' instead")]
	public float 下丕世下丟与丑与丏
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	public TweenVolume() { }

	public static TweenVolume Begin(GameObject 七丙丛丕丘七且丒不, float 不丅七丞与丕丘丙丐, float 丘丟专丅专丕丝丆丘) { }

	public AudioSource get_audioSource() { }

	public float get_value() { }

	public float get_volume() { }

	public void set_value(float 丁丗世下七丒丑丏丒) { }

	public void set_volume(float 丁丗世下七丒丑丏丒) { }

	public override void SetEndToCurrentValue() { }

	public override void SetStartToCurrentValue() { }

	protected override void 一丈丘一丛丆且下丄(float 世且下丗丈丟丛丆丘, bool 丏丛丏不下丗丒丂与) { }

}
