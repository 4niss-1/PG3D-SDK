namespace PGCompany.AssetBundles_v3;

internal sealed class AssetBundlesCellView : PGBehaviour
{
	public enum 下丒不七专七七丒丄 : int
	{
		None = 0,
		Normal = 1,
		Paused = 2,
		Downloading = 3,
		IsInQueue = 4,
		Unavailable = 5,
	}

	[SerializeField]
	private GameObject _holder; //Field offset: 0x50
	[SerializeField]
	private GameObject _normalStateContainer; //Field offset: 0x58
	[SerializeField]
	private GameObject _downloadingStateContainer; //Field offset: 0x60
	[SerializeField]
	private GameObject _queueStateContainer; //Field offset: 0x68
	[SerializeField]
	private GameObject _pauseStateContainer; //Field offset: 0x70
	[SerializeField]
	private GameObject _notInternetStateContainer; //Field offset: 0x78
	[SerializeField]
	private UISprite _progressDowmloadingSprite; //Field offset: 0x80
	[SerializeField]
	private UILabel _progressDowmloadingLabel; //Field offset: 0x88
	private 丗丑丆东丑世不丆丛 丝丑丏丂丄丒世丒丒; //Field offset: 0x90
	private 下丒不七专七七丒丄 七专丁东丘丟丞不丅; //Field offset: 0x98
	private 下丒不七专七七丒丄 丈七不万丑一且丅丐; //Field offset: 0x9C

	internal 下丒不七专七七丒丄 丝世丁丌丘下丙丁丈
	{
		internal get { } //Length: 7
	}

	public AssetBundlesCellView() { }

	private void OnDisable() { }

	private void Update() { }

	private void 丁一万上万东专丑丞() { }

	internal 下丒不七专七七丒丄 丄且丏世丞丛丗一丒() { }

	private void 丑丗丞七丅丐万世一() { }

	internal void 丘丅业丅不丑丟丗丟(七丗丛丁丗与三不万 丂丐与丑下丒丁世丆) { }

	internal void 丘丅业丅不丑丟丗丟(丞丄丕一上丂丟世丅 丕丕丅三丙不与丌丞) { }

	internal void 丘丅业丅不丑丟丗丟(丗丑丆东丑世不丆丛 丛下一丗一丆丕七丗) { }

	private void 丘丅业丅不丑丟丗丟() { }

	private void 丘丘丑丐丗丏丆丁丗() { }

}
