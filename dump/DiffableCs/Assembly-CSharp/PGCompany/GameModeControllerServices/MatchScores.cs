namespace PGCompany.GameModeControllerServices;

public class MatchScores : PhotonEventBehaviour, 业丐丌专七丞丙丘丌
{
	protected enum 丒丒丈专丒丆丁与丐
	{
		UpdatePlayerScore = 0,
		ResetAllScores = 1,
		UpdateTeamScore = 2,
	}

	internal Action<string, int> 丞业丘下东丄且万丅; //Field offset: 0x30
	private Dictionary<string, int> 万专七上且与丄丛丛; //Field offset: 0x38

	public MatchScores() { }

	public virtual bool OnEventFired(byte 丒丐丑万丝丗七丕丑, object[] 不丈丘丙丐丆丅一丆) { }

	private void 七丅七丅丒丈上与丘(string 下丙丘万上不丞业丟, int 丅丈丘丛丕丑且且丛) { }

	protected virtual void 丏不世且丙丑丌丁丞() { }

	internal int 丘丘上丘丄丑丑丏不(string 下丙丘万上不丞业丟) { }

}
