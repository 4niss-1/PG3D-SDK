namespace PGCompany.HealthMetrics.Metrics;

public sealed class 丘丌且丙丑三丐世丝 : 丌丛丗丐下丗不丄丄, IDisposable
{
	public enum 万丛世世丄丆丟丂丝
	{
		None = 0,
		MatchmakingStart = 1,
		RoomFound = 2,
		RoomJoined = 3,
		MapLoadStart = 4,
		MapLoaded = 5,
		GameSceneActive = 6,
		GameSceneStarted = 7,
		GameStacksLoaded = 8,
		ResumeJoinedToMatchRoom = 9,
		FirstFrame = 10,
	}

	private bool 丛丁下丈世专丄丑丌; //Field offset: 0x10
	private double 三丘丌丒不上丝三丌; //Field offset: 0x18
	private string 下丌丞丝丁上与丕丛; //Field offset: 0x20
	private bool 丁丌丄业丌丛丝东下; //Field offset: 0x28
	private readonly Dictionary<万丛世世丄丆丟丂丝, long> 丈一丄丈一一不世丙; //Field offset: 0x30
	private 万丛世世丄丆丟丂丝 丒丝一丂专世上且丟; //Field offset: 0x38

	public 上东上丙丈丏业丗丞 万丗丑东丐与丟下业
	{
		 get { } //Length: 6
	}

	public 丘丌且丙丑三丐世丝() { }

	public void Dispose() { }

	public 上东上丙丈丏业丗丞 丁丏东七东丘丂丌丌() { }

	public void 丄丙丞下不丗丒万不(万丛世世丄丆丟丂丝 丂丒丒东上丛丕与丆) { }

	public void 三丄专三与万一丅专(string 丌丕丘丁丅七丆业丈) { }

	public void 三丟丙丐丏七丆丛世() { }

	public void 丗东丂丒丗丄丗丝丌() { }

	public Dictionary<string, object> 丙三不丐不业三丘业() { }

	private static string 丛丅丝丕丙丗丅世丈(万丛世世丄丆丟丂丝 丂丒丒东上丛丕与丆) { }

	private static string 丞丌世丑丙丗丘不丙(Dictionary<string, object> 专丝丂下上丛上丝丁) { }

}
