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

		internal void 丐丙三丒世业且上与(object sender, EventArgs args) { }

	}

	internal class MapHolderSettings
	{
		[SerializeField]
		private 不丙丕下不丙七丏丛 typeLayout; //Field offset: 0x10
		[SerializeField]
		private Texture texture; //Field offset: 0x18

		internal Texture Texture
		{
			internal get { } //Length: 5
		}

		internal 不丙丕下不丙七丏丛 TypeLayout
		{
			internal get { } //Length: 4
		}

		public MapHolderSettings() { }

		internal Texture get_Texture() { }

		internal 不丙丕下不丙七丏丛 get_TypeLayout() { }

	}

	[CompilerGenerated]
	private sealed class 上且丞丁万专丛丝上
	{
		public 不丙丕下不丙七丏丛 type; //Field offset: 0x10

		public 上且丞丁万专丛丝上() { }

		internal bool 丞丟三东三丁丐丗上(MapHolderSettings x) { }

	}

	[SerializeField]
	private 丁丝业下丄丙丈丝丟 layoutStyle; //Field offset: 0x20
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
	private UIToggle 且丂丘万下丂丙不丌; //Field offset: 0x70
	private UIWidget 丆世丂丐一上丌丛丐; //Field offset: 0x78

	public 丌且丛丒丌丟丄丑不 丕一丘世丞一下万不
	{
		 get { } //Length: 274
	}

	private bool 丟三丅丐丆丐丝丗丘
	{
		private get { } //Length: 29
	}

	public UIControlLayoutStyleSwitcher() { }

	private void Awake() { }

	public 丌且丛丒丌丟丄丑不 get_SelectedSecondFireMode() { }

	private void OnDestroy() { }

	private void Start() { }

	[CompilerGenerated]
	private void 七七丑丌丘丐丘丒七(object 丈丌与东不丁丌丏东, EventArgs 丗丐一丕丏丌丕且丐) { }

	[CompilerGenerated]
	private void 七不丟万丝上世丙东(object 丈丌与东不丁丌丏东, EventArgs 丗丐一丕丏丌丕且丐) { }

	private void 三丒丘丏丒丏丑世上(不丙丕下不丙七丏丛 丟丆丆丐丝丙万丑且) { }

	[CompilerGenerated]
	private void 不丁且丆丈丏三丐东(object 丈丌与东不丁丌丏东, 丒丕丗一上丛丂上七 丗丐一丕丏丌丕且丐) { }

	[CompilerGenerated]
	private void 与丅世丘三丆三万丏(object 丈丌与东不丁丌丏东, 丒丕丗一上丛丂上七 丗丐一丕丏丌丕且丐) { }

	private void 丗东丞不丈与下丈三() { }

	[CompilerGenerated]
	private void 且与不世七丛丒丁丐(object 丈丌与东不丁丌丏东, EventArgs 丗丐一丕丏丌丕且丐) { }

	private bool 世丞丒丝东上丘且七() { }

	private void 丘世丛一丌丞丛丏不() { }

	internal void 丘丘丑丐丗丏丆丁丗(bool 丒丂丐丘丂三丅丐丕) { }

}
