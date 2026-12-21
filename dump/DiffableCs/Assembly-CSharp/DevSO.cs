//Type is in global namespace

[CreateAssetMenu(fileName = "DevSO", menuName = "Rilisoft/SO/DevSO")]
public class DevSO : ScriptableObject
{
	private static DevSO _instance; //Field offset: 0x0
	[CompilerGenerated]
	private static Action 与丅丂丟丆万不丒丒; //Field offset: 0x8
	[Header("Universal Reward Window")]
	public bool disableUniversalRewardWindow; //Field offset: 0x18
	[Header("Season lobby")]
	public string SeasonLobbyName; //Field offset: 0x20
	[Header("Key mapping")]
	[SerializeField]
	internal 丒与三丘丝丙且丁丒 typeDevice; //Field offset: 0x28
	[SerializeField]
	internal 丕丑丙与丁丗丆七丐 newButtonTypeDEBUG; //Field offset: 0x2C
	[Header("Task Hub AB")]
	[SerializeField]
	internal bool taskHubAB; //Field offset: 0x30
	[Header("Pixel Pass AB")]
	[SerializeField]
	internal bool pixelPassAB; //Field offset: 0x31

	internal static event Action 与丅丂丟丆万不丒丒
	{
		[CompilerGenerated]
		internal add { } //Length: 184
		[CompilerGenerated]
		internal remove { } //Length: 184
	}

	internal static DevSO Instance
	{
		internal get { } //Length: 239
	}

	public DevSO() { }

	internal static DevSO get_Instance() { }

	internal bool 丂丙三不丆下丙世业() { }

	[CompilerGenerated]
	internal static void 不三丆下丅丆丒丒丘(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static void 不业丕三丐丛七丌世(Action 丒丂丐丘丂三丅丐丕) { }

	internal void 世丝世与东丛下七丏() { }

}
