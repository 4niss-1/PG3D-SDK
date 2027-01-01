namespace PGCompany.GameModeHub;

internal sealed class TournamentResultsAppearAnimation : MonoBehaviour
{
	private sealed class RevealStep
	{
		[SerializeField]
		internal UIWidget Target; //Field offset: 0x10
		[SerializeField]
		internal float Start; //Field offset: 0x18
		[SerializeField]
		internal float Duration; //Field offset: 0x1C
		[SerializeField]
		internal float Offset; //Field offset: 0x20
		[SerializeField]
		internal MonoBehaviour CountUp; //Field offset: 0x28
		[SerializeField]
		internal float CountDuration; //Field offset: 0x30
		internal Vector3 RestPosition; //Field offset: 0x34
		internal float RestAlpha; //Field offset: 0x40
		internal bool IsCountStarted; //Field offset: 0x44

		public RevealStep() { }

	}

	[SerializeField]
	private float _startDelay; //Field offset: 0x20
	[SerializeField]
	private float _readHold; //Field offset: 0x24
	[SerializeField]
	private RevealStep[] _steps; //Field offset: 0x28
	private float 丁三一丌丌丈丘且业; //Field offset: 0x30
	private float 不上业丘万万一专万; //Field offset: 0x34
	private bool 一丝丑丞丁丒与三一; //Field offset: 0x38
	private bool 丐丞丄丗丏丏东一丂; //Field offset: 0x39

	internal bool 丑不一丘世丗丏丆丄
	{
		 get { } //Length: 5
	}

	public TournamentResultsAppearAnimation() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Update() { }

	private void 三东丂上丞七丞丌丁(float 丐业丁丞不丕且与七) { }

	internal bool 丕丑丌丏丐万下世一() { }

	private void 丘丂丐丛丄丕七三万() { }

	private void 丞丅丈一丑万一丞业(float 丐业丁丞不丕且与七) { }

	internal void 丞丛下丁丆丁三三丕() { }

}
