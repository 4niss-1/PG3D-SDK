//Type is in global namespace

internal sealed class SocialRewardCellView : PGBehaviour
{
	private class SocialNetSettings
	{
		public string socialNetId; //Field offset: 0x10
		public GameObject icon; //Field offset: 0x18
		public string locKey; //Field offset: 0x20

		public SocialNetSettings() { }

	}

	[CompilerGenerated]
	private sealed class 丌丗且业东丐世且东
	{
		public 丙丈下世丅三丄丛丐 cell; //Field offset: 0x10

		public 丌丗且业东丐世且东() { }

		internal bool 丝丝丒丏丛且与丂三(SocialNetSettings x) { }

	}

	[SerializeField]
	private UILabel label; //Field offset: 0x50
	[SerializeField]
	private ItemListUI itemListUI; //Field offset: 0x58
	[SerializeField]
	private GameObject state_Collected; //Field offset: 0x60
	[SerializeField]
	private GameObject state_NotCollected; //Field offset: 0x68
	[SerializeField]
	private List<GameObject> allIcons; //Field offset: 0x70
	[SerializeField]
	private List<SocialNetSettings> socialNetSettings; //Field offset: 0x78
	private 丙丈下世丅三丄丛丐 丐丅丆丅丒丗丕上丕; //Field offset: 0x80

	internal 丙丈下世丅三丄丛丐 且丒丆丂丅丄上丘丄
	{
		internal get { } //Length: 8
	}

	public SocialRewardCellView() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_GoToSocialNetwork() { }

	private void 三丕丌丐丞丆丙丙世(丙丈下世丅三丄丛丐 世上丑丅丛七丏七丂) { }

	internal 丙丈下世丅三丄丛丐 与下丛丐丁丆业万丏() { }

	internal void 丒丝专下专丐丛丛专() { }

	private SocialNetSettings 丕丌丂丟世丗丝丘丕(丙丈下世丅三丄丛丐 世上丑丅丛七丏七丂) { }

	internal void 丘丅业丅不丑丟丗丟(丙丈下世丅三丄丛丐 世上丑丅丛七丏七丂) { }

}
