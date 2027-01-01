namespace PGCompany.GameModeHub;

internal sealed class GMHCategoryTournamentComponent : ViewComponentGMHEntityBase
{
	internal enum 丌丂不丁丕丝业不不
	{
		ActiveFirstEnter = 0,
		ActiveDefault = 1,
		ActiveCollectReward = 2,
		EndedCollectReward = 3,
	}

	[SerializeField]
	private GameObject enabledState; //Field offset: 0x58
	[SerializeField]
	private GameObject disableIfLockedByXP; //Field offset: 0x60
	[SerializeField]
	private List<GameObject> state_Active_FirstEnter; //Field offset: 0x68
	[SerializeField]
	private List<GameObject> state_Active_Default; //Field offset: 0x70
	[SerializeField]
	private List<GameObject> state_Active_CollectReward; //Field offset: 0x78
	[SerializeField]
	private List<GameObject> state_Ended_CollectReward; //Field offset: 0x80
	[SerializeField]
	private UILabel seasonLabel; //Field offset: 0x88
	[SerializeField]
	private UILabel titleLabel; //Field offset: 0x90
	[SerializeField]
	private TimerUI untilEndTimerUI; //Field offset: 0x98
	[SerializeField]
	private UILabel placeLabel; //Field offset: 0xA0
	[SerializeField]
	private GameObject toTopContainer; //Field offset: 0xA8
	[SerializeField]
	private UILabel toTopLabel; //Field offset: 0xB0
	private 七丐丈丆与丂丐丆一 丐丕丘丛丛丗不丝万; //Field offset: 0xB8

	public GMHCategoryTournamentComponent() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public override void Setup(丑与丁丅丌与丟七丑 业丐丂与丕丙丒丛不) { }

	private void 丁丈丟万专万丅上七() { }

	private void 丆一专丝丒丗丄世一() { }

	private void 丈与一不丑丄丙丟丞() { }

	internal static 丌丂不丁丕丝业不不 与丗丑丘丐丟丄七丐(bool 万丘丕丝丗丘丛丛丁, bool 丆丏一丘下万丟与一, bool 丌丙丒专丛丁业丐七, bool 与且不万丒丏丞丞丄) { }

	private void 且三丁东丈丐丟丝丘() { }

	private void 丘且丙丅三三丑丘丌() { }

	private void 丝与丆下丒丛丆丕丘(丆丕专七专丈丑三丞 不丈丘丙丐丆丅一丆) { }

	[CompilerGenerated]
	private void 丟万丌丟丕丝丞丒丛() { }

}
