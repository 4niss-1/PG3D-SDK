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

	private void 丅丈丝丐丘丄世丌业() { }

	private void 下丘不丝丅一丛丟丙() { }

	[CompilerGenerated]
	internal static void 丐丕不万七丄不丌与(bool 丏一丒专丗专丘丒七) { }

}
