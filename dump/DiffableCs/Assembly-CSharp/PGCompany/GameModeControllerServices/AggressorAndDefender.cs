namespace PGCompany.GameModeControllerServices;

public class AggressorAndDefender : PhotonEventBehaviour, 业丐丌专七丞丙丘丌
{
	internal struct 丂丂与丘专下丟丌万
	{
		internal 丄丕丛不丞不万专世 丄丕丛不丞不万专世; //Field offset: 0x0
		internal double 丐丗七东丁丂丑七丌; //Field offset: 0x8

		internal 丂丂与丘专下丟丌万(丄丕丛不丞不万专世 丄丞丑丟丌丏丆丛下, double 丂丅业一丞下丂三丙) { }

	}

	internal enum 丄丕丛不丞不万专世
	{
		Neutral = 0,
		Aggressor = 1,
		Defender = 2,
	}

	private enum 丒丒丈专丒丆丁与丐
	{
		UpdateStatus = 0,
	}

	internal static Action<string, 丂丂与丘专下丟丌万> 一上东丄丛一不丑丂; //Field offset: 0x0
	private readonly Dictionary<string, 丂丂与丘专下丟丌万> 东丅丌丞丈丁丈丄丝; //Field offset: 0x30

	public AggressorAndDefender() { }

	public bool OnEventFired(byte 丒丐丑万丝丗七丕丑, object[] 不丈丘丙丐丆丅一丆) { }

	private void 下丄与且专丕丈丂丌(string 丞丂丟世丞丐与丝丅, 丄丕丛不丞不万专世 丛万丝丌世丙且东上, double 丂丅业一丞下丂三丙) { }

	internal 丂丂与丘专下丟丌万 东丛七与丏丄丒丁丂(string 丞丂丟世丞丐与丝丅) { }

}
