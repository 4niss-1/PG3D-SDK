namespace PGCompany.BattlePass;

[CreateAssetMenu(fileName = "BPCharacterPositions", menuName = "Rilisoft/SO/BPCharacterPositions")]
internal class BPCharacterPositions : ScriptableObject
{
	public class PositionDescription
	{
		[SerializeField]
		internal string ItemId; //Field offset: 0x10
		[SerializeField]
		internal Vector3 Position; //Field offset: 0x18
		[SerializeField]
		internal Vector3 Rotation; //Field offset: 0x24
		[SerializeField]
		internal Vector3 axisOfRotationOffset; //Field offset: 0x30

		public PositionDescription() { }

	}

	[CompilerGenerated]
	private sealed class 丆上且丂丙三下丗丘
	{
		public string itemId; //Field offset: 0x10

		public 丆上且丂丙三下丗丘() { }

		internal bool 三业世丕一丘一丛丕(PositionDescription s) { }

	}

	private static BPCharacterPositions _instance; //Field offset: 0x0
	[SerializeField]
	private List<PositionDescription> Storage; //Field offset: 0x18

	internal static BPCharacterPositions Instance
	{
		internal get { } //Length: 239
	}

	public BPCharacterPositions() { }

	internal static BPCharacterPositions get_Instance() { }

	internal static PositionDescription 与且东下丆专丝丞专(string 丅丅丈东三丈且东世) { }

}
