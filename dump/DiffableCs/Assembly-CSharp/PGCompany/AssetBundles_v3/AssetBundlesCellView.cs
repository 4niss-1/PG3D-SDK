namespace PGCompany.AssetBundles_v3;

internal sealed class AssetBundlesCellView : PGBehaviour
{
	internal enum 不丄丟丆丆丙且丒与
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
	private 七丂丕下三丈业丑丌 三丑丟专不丌丗万丅; //Field offset: 0x90
	private 不丄丟丆丆丙且丒与 丂丘丕丙丞丑上丙一; //Field offset: 0x98
	private 不丄丟丆丆丙且丒与 丘丝丝丁丝专与丐丑; //Field offset: 0x9C

	internal 不丄丟丆丆丙且丒与 丒丙上丌且丄丁一丆
	{
		 get { } //Length: 7
	}

	public AssetBundlesCellView() { }

	private void OnDisable() { }

	private void Update() { }

	private void 一与丑丗且丆丕不丕() { }

	internal 不丄丟丆丆丙且丒与 丂业丅七丗丏丐与丕() { }

	internal void 丅丞与业世七丂万丂(丅万丟丂丆丙且一丂 且丙上七世丐万且丂) { }

	internal void 丅丞与业世七丂万丂(七业丄上世丞丁世丙 丆丂专上丄丄且丟丗) { }

	internal void 丅丞与业世七丂万丂(七丂丕下三丈业丑丌 上专丅丆丈专丆丂丈) { }

	private void 丅丞与业世七丂万丂() { }

	private void 丆丕专丄丄丏不丁丛() { }

	private void 丆丙七三丑丞七丐丈() { }

}
