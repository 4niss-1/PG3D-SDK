namespace PGCompany;

internal class ClanWarTributeChestController : Singleton<ClanWarTributeChestController>
{
	private enum 丑一不丂东万万一丄 : int
	{
		None = 0,
		NotInClanWar = 1,
		IncomeTimer = 2,
		Available = 3,
		UnderSiege = 4,
		NoIncome = 5,
		GoblinCollect = 6,
	}

	[SerializeField]
	private GameObject _notInWarContainer; //Field offset: 0x20
	[SerializeField]
	private GameObject _incomeTimerContainer; //Field offset: 0x28
	[SerializeField]
	private GameObject _availableContainer; //Field offset: 0x30
	[SerializeField]
	private GameObject _underSiegeContainer; //Field offset: 0x38
	[SerializeField]
	private GameObject _noIncomeContainer; //Field offset: 0x40
	[SerializeField]
	private GameObject _goblinCollectContainer; //Field offset: 0x48
	[SerializeField]
	private GameObject _buffSilverContainer; //Field offset: 0x50
	[SerializeField]
	private TextMeshBounds _timerTextMeshBounds; //Field offset: 0x58
	[SerializeField]
	private TextMeshBounds _silverTextMeshBounds; //Field offset: 0x60
	[SerializeField]
	private TextMeshBounds _silverBuffTextMeshBounds; //Field offset: 0x68
	[SerializeField]
	private TextMeshBounds _valorTextMeshBounds; //Field offset: 0x70
	private 丑一不丂东万万一丄 世不丕丁丟丑且且丅; //Field offset: 0x78
	private Dictionary<丑一不丂东万万一丄, GameObject> 丟丕丆万丞不丄与上; //Field offset: 0x80
	private Coroutine 丅与丂且世丞丁且丂; //Field offset: 0x88

	public ClanWarTributeChestController() { }

	private void Awake() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void 万丅业世世丐丈下丘(List<且丄丂下丝丙丘业丒> 世丟丞丝三丝丗丁丆) { }

	private void 丈七丞丘丕丕东丞丄(丑一不丂东万万一丄 且专丆丑与丂丟不与) { }

	private void 丈专丙且丗丙业丌丟() { }

	internal void 丗上丟丐丏丅丐丏丈() { }

}
