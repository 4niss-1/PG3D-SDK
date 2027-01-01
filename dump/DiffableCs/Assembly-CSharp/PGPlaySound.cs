//Type is in global namespace

internal sealed class PGPlaySound : PGBehaviour
{
	public enum 丒丂丁丙东丂东丑丘
	{
		None = 0,
		OnEnable = 1,
		OnDisable = 2,
		OnClick = 3,
		OnPress = 4,
		OnRelease = 5,
	}

	public AudioClip clip; //Field offset: 0x50
	public 丒丂丁丙东丂东丑丘 trigger; //Field offset: 0x58

	public PGPlaySound() { }

	private void OnClick() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnPress(bool 丅丒上丆丈丂业不丘) { }

	internal void 丞丛下丁丆丁三三丕(AudioClip 丂一丝丆丗丝下上丘 = null) { }

}
