namespace PGCompany.BattlePass;

[CreateAssetMenu(fileName = "BPCharacterPositions", menuName = "Rilisoft/SO/BPCharacterPositions")]
internal class BPCharacterPositions : ScriptableObject
{
	internal class PositionDescription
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
	private sealed class 丝七丈下丘丕三与专
	{
		public string itemId; //Field offset: 0x10

		public 丝七丈下丘丕三与专() { }

		internal bool 三丂丐丕丅丛且下丛(PositionDescription s) { }

	}

	private static BPCharacterPositions _instance; //Field offset: 0x0
	[SerializeField]
	private List<PositionDescription> Storage; //Field offset: 0x18

	internal static BPCharacterPositions Instance
	{
		 get { } //Length: 239
	}

	public BPCharacterPositions() { }

	internal static BPCharacterPositions get_Instance() { }

	internal static PositionDescription 丕丄丏丞丆一上不业(string 丘专丙丟丌下丝丈丂) { }

}
