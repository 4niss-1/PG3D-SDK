//Type is in global namespace

public class TournamentReward : ICloneable, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<七丗丛丁丗与三不万, String> <>9__8_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string 丂丙丏与业与丄丘丄(七丗丛丁丗与三不万 x) { }

	}

	public int newLeague; //Field offset: 0x10
	public int newScores; //Field offset: 0x14
	public int resultPlace; //Field offset: 0x18
	public int resultScores; //Field offset: 0x1C
	public int seasonId; //Field offset: 0x20
	internal List<七丗丛丁丗与三不万> reward; //Field offset: 0x28
	[SerializeField]
	private List<String> _reward; //Field offset: 0x30

	public TournamentReward() { }

	public override object Clone() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}
