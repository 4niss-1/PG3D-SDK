//Type is in global namespace

[CreateAssetMenu(fileName = "DevSO", menuName = "Rilisoft/SO/DevSO")]
public class DevSO : ScriptableObject
{
	private static DevSO _instance; //Field offset: 0x0
	[CompilerGenerated]
	private static Action 丐丅丏丟万丝丅丑不; //Field offset: 0x8
	[Header("Universal Reward Window")]
	public bool disableUniversalRewardWindow; //Field offset: 0x18
	[Header("Season lobby")]
	public string SeasonLobbyName; //Field offset: 0x20
	[Header("Key mapping")]
	[SerializeField]
	internal 业上丞丙丝不丆上且 typeDevice; //Field offset: 0x28
	[SerializeField]
	internal 业丆专下丂丈与与丛 newButtonTypeDEBUG; //Field offset: 0x2C
	[Header("Task Hub AB")]
	[SerializeField]
	internal bool taskHubAB; //Field offset: 0x30
	[Header("Pixel Pass AB")]
	[SerializeField]
	internal bool pixelPassAB; //Field offset: 0x31

	internal static event Action 丐丅丏丟万丝丅丑不
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	internal static DevSO Instance
	{
		 get { } //Length: 239
	}

	public DevSO() { }

	internal static DevSO get_Instance() { }

	[CompilerGenerated]
	internal static void 丅丝业业丏不丈丂一(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal static void 三丞丐丕丁三与世上(Action 丁丗世下七丒丑丏丒) { }

	internal bool 丒业丅丟下丅丑且丟() { }

	internal void 丟七业东丘七丌丁丕() { }

}
