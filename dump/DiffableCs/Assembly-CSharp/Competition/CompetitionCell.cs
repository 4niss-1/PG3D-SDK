namespace Competition;

internal sealed class CompetitionCell : PGBehaviour
{
	public GameObject playerCellObject; //Field offset: 0x50
	public GameObject leagueCellObject; //Field offset: 0x58
	public GameObject updatingDataCellObject; //Field offset: 0x60
	public CompetitionPlayerCell competitionPlayerCell; //Field offset: 0x68
	public CompetitionLeagueChangeCell competitionLeagueChangeCell; //Field offset: 0x70
	public CompetitionUpdatingDataCell competitionUpdatingDataCell; //Field offset: 0x78

	public CompetitionCell() { }

	public void SetAsLeague() { }

	public void SetAsPlayer() { }

	public void SetUpdatingData() { }

	public void U_OnClick() { }

	[CompilerGenerated]
	internal static void 专丌丅丘丒业专丄丄(bool 丅丄丐丝丈丌丒丕不) { }

	private void 业下下不丑丕丑丕不() { }

	private void 丝丟专丐万丛专丟丐() { }

}
