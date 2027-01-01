//Type is in global namespace

public class TournamentReward : ICloneable, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丅万丟丂丆丙且一丂, string> <>9__8_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string 上丑丁丗专丁业且丑(丅万丟丂丆丙且一丂 x) { }

	}

	public int newLeague; //Field offset: 0x10
	public int newScores; //Field offset: 0x14
	public int resultPlace; //Field offset: 0x18
	public int resultScores; //Field offset: 0x1C
	public int seasonId; //Field offset: 0x20
	internal List<丅万丟丂丆丙且一丂> reward; //Field offset: 0x28
	[SerializeField]
	private List<string> _reward; //Field offset: 0x30

	public TournamentReward() { }

	public object Clone() { }

	public void OnAfterDeserialize() { }

	public void OnBeforeSerialize() { }

}
