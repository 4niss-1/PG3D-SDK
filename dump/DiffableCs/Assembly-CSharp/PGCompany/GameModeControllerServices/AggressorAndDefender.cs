namespace PGCompany.GameModeControllerServices;

public class AggressorAndDefender : PhotonEventBehaviour, 丂丘东丈三丏专丈专
{
	private enum 与丞七不丑丌丕丘丂 : int
	{
		UpdateStatus = 0,
	}

	public struct 丏丒丛七专丒丗丅上
	{
		internal 丕丆三丒丘业丅丘七 丕丆三丒丘业丅丘七; //Field offset: 0x0
		internal double 万丏丈世丗下与上丙; //Field offset: 0x8

		internal 丏丒丛七专丒丗丅上(丕丆三丒丘业丅丘七 世丐丏丛东丈丒与万, double 且专丅丆七丅业丈丅) { }

	}

	public enum 丕丆三丒丘业丅丘七 : byte
	{
		Neutral = 0,
		Aggressor = 1,
		Defender = 2,
	}

	internal static Action<String, 丏丒丛七专丒丗丅上> 丗与丈东丘丅东丐丗; //Field offset: 0x0
	private readonly Dictionary<String, 丏丒丛七专丒丗丅上> 丝丆丒七上丟一丟丟; //Field offset: 0x30

	public AggressorAndDefender() { }

	public override bool OnEventFired(byte 丄三东丂丘丅丅丄一, Object[] 丗丐一丕丏丌丕且丐) { }

	private void 三不不丙丕丄丝丏丐(string 丐丏上丑上下丆丘万, 丕丆三丒丘业丅丘七 世七丏丘丗丏丕丛丑, double 且专丅丆七丅业丈丅) { }

	internal 丏丒丛七专丒丗丅上 与业丌丝丞丌丂丅丞(string 丐丏上丑上下丆丘万) { }

}
