namespace PGCompany;

internal class ClanWarTributeChestController
{
	private enum 丛丟丞不一丆丌丘丌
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
	private 丛丟丞不一丆丌丘丌 丄且丕且丛丌丈与丌; //Field offset: 0x78
	private Dictionary<丛丟丞不一丆丌丘丌, GameObject> 丙丅不丒且丌业不丟; //Field offset: 0x80
	private Coroutine 业丘丄不丞专丆世三; //Field offset: 0x88

	public ClanWarTributeChestController() { }

	private void Awake() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void 丘丙东专一丕丙丌世() { }

	internal void 丙丄丐不丕丟万丟丏() { }

	private void 东东一上业丏与丌丕(丛丟丞不一丆丌丘丌 下上丞丐专三丁三丕) { }

	private void 丞丆与丒丝丄丄丟丁(List<丐与下丘丁丒丁三丙> 丗丄与丛丙丏丂不丆) { }

}
