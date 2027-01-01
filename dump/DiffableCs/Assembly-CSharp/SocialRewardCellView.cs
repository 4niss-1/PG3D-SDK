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
	private sealed class 专丅专丟世一丛丌世
	{
		public 丄且且丅与一业丂丞 cell; //Field offset: 0x10

		public 专丅专丟世一丛丌世() { }

		internal bool 丞一专丐丈丗丟万丕(SocialNetSettings x) { }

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
	private 丄且且丅与一业丂丞 丝不丏丑不不丈世丒; //Field offset: 0x80

	internal 丄且且丅与一业丂丞 丂丘丈专七丅丏丄丛
	{
		 get { } //Length: 8
	}

	public SocialRewardCellView() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_GoToSocialNetwork() { }

	internal void 丅丞与业世七丂万丂(丄且且丅与一业丂丞 世丘丂且丄丗一七世) { }

	internal void 丆一专丝丒丗丄世一() { }

	private SocialNetSettings 万丆世专丟丆丈三丑(丄且且丅与一业丂丞 世丘丂且丄丗一七世) { }

	internal 丄且且丅与一业丂丞 丘业丙上丙上丗丝丕() { }

	private void 丞一丞丆丌丌丞万不(丄且且丅与一业丂丞 世丘丂且丄丗一七世) { }

}
