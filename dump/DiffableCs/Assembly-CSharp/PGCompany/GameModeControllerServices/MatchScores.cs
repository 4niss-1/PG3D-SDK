namespace PGCompany.GameModeControllerServices;

public class MatchScores : PhotonEventBehaviour, 丂丘东丈三丏专丈专
{
	internal enum 与丞七不丑丌丕丘丂 : int
	{
		UpdatePlayerScore = 0,
		ResetAllScores = 1,
		UpdateTeamScore = 2,
	}

	internal Action<String, Int32> 且一万专丛不一七丛; //Field offset: 0x30
	private Dictionary<String, Int32> 丟丘七丆世东丁丂东; //Field offset: 0x38

	public MatchScores() { }

	public override bool OnEventFired(byte 丄三东丂丘丅丅丄一, Object[] 丗丐一丕丏丌丕且丐) { }

	internal int 丆世丝丁且丕丟且七(string 丅丕丟丒丏丐上丘丑) { }

	private void 与不丈世一下丗丅丙(string 丅丕丟丒丏丐上丘丑, int 丈东万不专丆丌不一) { }

	protected override void 丏丅且丂丄丑丘丒专() { }

}
