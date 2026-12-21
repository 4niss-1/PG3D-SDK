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
	private float 丐不丙丐丅丐丛丝丗; //Field offset: 0x30
	private float 丞万专丗与下丘丛丐; //Field offset: 0x34
	private bool 丟丐丒不业丐丅丕不; //Field offset: 0x38
	private bool 丑丏三不七一丙丂丝; //Field offset: 0x39

	internal bool 且丂丏丗世丄丗下丞
	{
		internal get { } //Length: 5
	}

	public TournamentResultsAppearAnimation() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Update() { }

	private void 丄丄丌七丕且丞丘丄(float 丄且丙丐上丞丅且丅) { }

	private void 丐专东且丞三丟不上(float 丄且丙丐上丞丅且丅) { }

	private void 丑东丂丘与一丗业世() { }

	internal bool 业丆下丆丞万丐丒丒() { }

	internal void 业丌上与丆东丒丅丌() { }

}
