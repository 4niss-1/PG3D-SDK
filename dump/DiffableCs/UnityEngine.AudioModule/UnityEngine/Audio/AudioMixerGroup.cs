namespace UnityEngine.Audio;

[NativeHeader("Modules/Audio/Public/AudioMixerGroup.h")]
public class AudioMixerGroup : Object, ISubAssetNotDuplicatable
{

	[NativeProperty]
	public AudioMixer audioMixer
	{
		 get { } //Length: 144
	}

	internal AudioMixerGroup() { }

	public AudioMixer get_audioMixer() { }

	private static nint get_audioMixer_Injected(nint _unity_self) { }

}
