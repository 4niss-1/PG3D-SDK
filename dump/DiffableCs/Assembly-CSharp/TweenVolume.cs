//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Volume")]
[RequireComponent(typeof(AudioSource))]
public class TweenVolume : UITweener
{
	[Range(0, 1)]
	public float from; //Field offset: 0x80
	[Range(0, 1)]
	public float to; //Field offset: 0x84
	private AudioSource 丈且不世万丟东丄业; //Field offset: 0x88

	[Obsolete("Use 'value' instead")]
	public float 丁丄下专一且下丕上
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	public AudioSource 丅且丁一丗下丟丈丏
	{
		 get { } //Length: 364
	}

	public float 丒丂丐丘丂三丅丐丕
	{
		 get { } //Length: 140
		 set { } //Length: 144
	}

	public TweenVolume() { }

	public static TweenVolume Begin(GameObject 东丂东下丂与下丂与, float 上丆丈丗且丝丙丞七, float 丌七业丈丘三丂一丙) { }

	public AudioSource get_audioSource() { }

	public float get_value() { }

	public float get_volume() { }

	public void set_value(float 丒丂丐丘丂三丅丐丕) { }

	public void set_volume(float 丒丂丐丘丂三丅丐丕) { }

	public virtual void SetEndToCurrentValue() { }

	public virtual void SetStartToCurrentValue() { }

	protected virtual void 上下丞东丆丒丒丄三(float 丄与丈丘丘东丌丆丌, bool 丌丐不专业丄丞丁与) { }

}
