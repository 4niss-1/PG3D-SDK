//Type is in global namespace

internal sealed class PGPlaySound : PGBehaviour
{
	internal enum 不丛与丛丐七丌丂丙 : int
	{
		None = 0,
		OnEnable = 1,
		OnDisable = 2,
		OnClick = 3,
		OnPress = 4,
		OnRelease = 5,
	}

	public AudioClip clip; //Field offset: 0x50
	public 不丛与丛丐七丌丂丙 trigger; //Field offset: 0x58

	public PGPlaySound() { }

	private void OnClick() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnPress(bool 东丕与丒丅不丟丈上) { }

	internal void 业丌上与丆东丒丅丌(AudioClip 与丂万三不丞一丆丙 = null) { }

}
