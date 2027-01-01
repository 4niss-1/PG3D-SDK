//Type is in global namespace

[RequireComponent(typeof(UIToggle))]
public class UIControlLayoutStyleSwitcher : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static EventHandler <>9__17_2; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 丅丟丑业丝丁不丏与(object sender, EventArgs args) { }

	}

	public class MapHolderSettings
	{
		[SerializeField]
		private 世丞下与丆丛丁世丕 typeLayout; //Field offset: 0x10
		[SerializeField]
		private Texture texture; //Field offset: 0x18

		internal Texture Texture
		{
			 get { } //Length: 5
		}

		internal 世丞下与丆丛丁世丕 TypeLayout
		{
			 get { } //Length: 4
		}

		public MapHolderSettings() { }

		internal Texture get_Texture() { }

		internal 世丞下与丆丛丁世丕 get_TypeLayout() { }

	}

	[CompilerGenerated]
	private sealed class 丁丏丌一丗七且业丄
	{
		public 世丞下与丆丛丁世丕 type; //Field offset: 0x10

		public 丁丏丌一丗七且业丄() { }

		internal bool 丑东东七丛丌与不丄(MapHolderSettings x) { }

	}

	[SerializeField]
	private 丝丅丁丛丐万七丁世 layoutStyle; //Field offset: 0x20
	public UIToggle topCheckbox; //Field offset: 0x28
	public SettingsToggleButtons aimingCheckbox; //Field offset: 0x30
	public SettingsToggleButtons autoShootingCheckbox; //Field offset: 0x38
	public ButtonHandler openControlsButton; //Field offset: 0x40
	public List<MapHolderSettings> MapHolderSettingsList; //Field offset: 0x48
	public UITexture mapHolder; //Field offset: 0x50
	[Header("Second fire mode")]
	public UIToggle sniperModeButton; //Field offset: 0x58
	public UIToggle onModeButton; //Field offset: 0x60
	public UIToggle offSniperModeButton; //Field offset: 0x68
	private UIToggle 丒丏丂东万东丏三丁; //Field offset: 0x70
	private UIWidget 丕上丅丞业东丟东丌; //Field offset: 0x78

	private bool 与三丏丏丞下丞东丒
	{
		 get { } //Length: 29
	}

	public 丏丕丈丕世丆业与丁 丙一丛上七丝丕七万
	{
		 get { } //Length: 274
	}

	public UIControlLayoutStyleSwitcher() { }

	private void Awake() { }

	public 丏丕丈丕世丆业与丁 get_SelectedSecondFireMode() { }

	private void OnDestroy() { }

	private void Start() { }

	[CompilerGenerated]
	private void 一丑不一三丁丁业一(object 丄世下七丄丏丟下丗, 专上不丑丙丄丄一丕 不丈丘丙丐丆丅一丆) { }

	internal void 丆丙七三丑丞七丐丈(bool 丁丗世下七丒丑丏丒) { }

	private void 万专万丙丑七世丕七() { }

	[CompilerGenerated]
	private void 三万下世万丐丙业下(object 丄世下七丄丏丟下丗, EventArgs 不丈丘丙丐丆丅一丆) { }

	private void 上丞丒丘万三丙专丄() { }

	[CompilerGenerated]
	private void 丏与且业下丑七上丌(object 丄世下七丄丏丟下丗, EventArgs 不丈丘丙丐丆丅一丆) { }

	[CompilerGenerated]
	private void 丑东丏丞与丁丙丑丝(object 丄世下七丄丏丟下丗, 专上不丑丙丄丄一丕 不丈丘丙丐丆丅一丆) { }

	[CompilerGenerated]
	private void 丗下丘丐丙七上一丒(object 丄世下七丄丏丟下丗, EventArgs 不丈丘丙丐丆丅一丆) { }

	private bool 丗丌与丛且丁丌东世() { }

	private void 世三不丁与丁丝丞丗(世丞下与丆丛丁世丕 丝下专丂下与丛东丏) { }

}
