namespace Rilisoft;

internal sealed class RateMiniGameController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丐不业丗七丐且丛上
	{
		public int index; //Field offset: 0x10
		public RateMiniGameController <>4__this; //Field offset: 0x18

		public 丐不业丗七丐且丛上() { }

		internal void 下丐世丒与丞丈丝丝(object sender, EventArgs e) { }

	}

	private readonly List<UILabel> _gameTitleLabels; //Field offset: 0x20
	private readonly Dictionary<丅丐不丈丐下丒丝丈, DateTime> _lastSentTimestamps; //Field offset: 0x28
	private IDisposable _backSubscription; //Field offset: 0x30
	private int _currentRatingInGui; //Field offset: 0x38
	private 丅丐不丈丐下丒丝丈 _gameMode; //Field offset: 0x3C
	[SerializeField]
	private GameObject _gameTitle; //Field offset: 0x40
	private string _miniGameRatingKey; //Field offset: 0x48
	[SerializeField]
	private GameObject _rateGameWindow; //Field offset: 0x50
	[SerializeField]
	private StarView[] _starViews; //Field offset: 0x58

	internal 丅丐不丈丐下丒丝丈 GameMode
	{
		internal get { } //Length: 4
		internal set { } //Length: 93
	}

	private string MiniGameRatingKey
	{
		private get { } //Length: 148
	}

	public RateMiniGameController() { }

	private void Awake() { }

	internal 丅丐不丈丐下丒丝丈 get_GameMode() { }

	private string get_MiniGameRatingKey() { }

	public void HandleSubmitRating() { }

	private void OnDestroy() { }

	internal void set_GameMode(丅丐不丈丐下丒丝丈 丒丂丐丘丂三丅丐丕) { }

	private void 丄丕业一丙丂丆与丑(int 七丘丕丌东丝丛丝万) { }

	private void 万丅专三万业丙丁丛() { }

	private void 丒丙丝下丁丂专丄丈() { }

	internal void 专丒丘丁丘丏丙丈丙(bool 丝丅丂丟与且丆丗丐) { }

	private void 丗不东丏丐丏丈丅不() { }

	private void 丕丐业丂丆专丟丌专(int 丄三东丂丘丅丅丄一) { }

	private void 东七专丅丞三业丑且(Dictionary<String, Object> 专丂业七三万东三且, Dictionary<Object, Object> 丝不丟丘丌丌业丏丆, List<Byte[]> 下丟业丕丞万丒三丂) { }

	[CompilerGenerated]
	private void 丞丄且世丏丌丞丈丁() { }

}
