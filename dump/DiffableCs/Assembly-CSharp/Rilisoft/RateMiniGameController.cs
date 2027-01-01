namespace Rilisoft;

internal sealed class RateMiniGameController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丄万丛丛丄丟丟丕丆
	{
		public int index; //Field offset: 0x10
		public RateMiniGameController <>4__this; //Field offset: 0x18

		public 丄万丛丛丄丟丟丕丆() { }

		internal void 丂丁专丘东丒丈丗丕(object sender, EventArgs e) { }

	}

	private readonly List<UILabel> _gameTitleLabels; //Field offset: 0x20
	private readonly Dictionary<三丌业丏专七丘三丕, DateTime> _lastSentTimestamps; //Field offset: 0x28
	private IDisposable _backSubscription; //Field offset: 0x30
	private int _currentRatingInGui; //Field offset: 0x38
	private 三丌业丏专七丘三丕 _gameMode; //Field offset: 0x3C
	[SerializeField]
	private GameObject _gameTitle; //Field offset: 0x40
	private string _miniGameRatingKey; //Field offset: 0x48
	[SerializeField]
	private GameObject _rateGameWindow; //Field offset: 0x50
	[SerializeField]
	private StarView[] _starViews; //Field offset: 0x58

	internal 三丌业丏专七丘三丕 GameMode
	{
		 get { } //Length: 4
		 set { } //Length: 93
	}

	private string MiniGameRatingKey
	{
		 get { } //Length: 148
	}

	public RateMiniGameController() { }

	private void Awake() { }

	internal 三丌业丏专七丘三丕 get_GameMode() { }

	private string get_MiniGameRatingKey() { }

	public void HandleSubmitRating() { }

	private void OnDestroy() { }

	internal void set_GameMode(三丌业丏专七丘三丕 丁丗世下七丒丑丏丒) { }

	private void 丆业丑世万丛万丛丅() { }

	private void 三与丄丗万丂丙业丅(int 丗丏丆丒丑业专丙东) { }

	[CompilerGenerated]
	private void 不丑丗丟且丛东下丄() { }

	private void 不丝专专丑丘丗专丂(Dictionary<string, object> 丁丂丈万且丂不丟丌, Dictionary<object, object> 丐丌丕丟丘专丒丐万, List<byte[]> 七丘丟专丙丗丒丛丕) { }

	internal void 世万丅与丝丁丂七丒(bool 不丑丘丒丘丈丗丗丐) { }

	private void 丘与丆丈丂七不丑丂() { }

	private void 丙丐与世丟丟世丑丄() { }

	private void 业丁万不丆世丆丟丂(int 丒丐丑万丝丗七丕丑) { }

}
