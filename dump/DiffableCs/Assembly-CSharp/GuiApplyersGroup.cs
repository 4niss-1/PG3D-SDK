//Type is in global namespace

[ExecuteInEditMode]
public class GuiApplyersGroup : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丕丒丈一万丗业丏世 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public IEnumerator<丘万世丅丂且万丐丅> load; //Field offset: 0x20
		public GuiApplyersGroup <>4__this; //Field offset: 0x28
		public int generation; //Field offset: 0x30
		public string categoryId; //Field offset: 0x38
		public string subcategoryId; //Field offset: 0x40

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 丕丒丈一万丗业丏世(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	internal static Func<String, Boolean> 丙丛丑丄丑丟丛丕丁; //Field offset: 0x0
	private const string 丑下丝丈不世丙丒下; //Field offset: 0x0
	internal static Func<String, Boolean> 世一且丐丏丑上万丛; //Field offset: 0x8
	internal static Func<String, Boolean> 丒专丑丛丐七丒丁丗; //Field offset: 0x10
	[CompilerGenerated]
	private Action 丗丁丈丌丞且丕丈世; //Field offset: 0x20
	public string category; //Field offset: 0x28
	public string subcategory; //Field offset: 0x30
	public GuiSettings guiSettings; //Field offset: 0x38
	public List<GuiApplyer> allGuiApplyers; //Field offset: 0x40
	public List<GuiColorApplyer> guiColorApplyers; //Field offset: 0x48
	public List<GuiSpriteApplyer> guiSpriteApplyers; //Field offset: 0x50
	public List<GuiTextureApplyer> guiTextureApplyers; //Field offset: 0x58
	public List<GuiShaderApplyer> guiShaderApplyers; //Field offset: 0x60
	public List<GuiMaterialApplyer> guiMaterialApplyers; //Field offset: 0x68
	public List<GuiPrefabApplyer> guiPrefabApplyers; //Field offset: 0x70
	public List<GuiLocalizationApplyer> guiLocalisationApplyers; //Field offset: 0x78
	public List<GuiPositionApplyer> guiPositionApplyers; //Field offset: 0x80
	public List<GuiScaleApplyer> guiScaleApplyers; //Field offset: 0x88
	private 丗万丙上丈不丙丟丂 丆业万丟丑世丗万丐; //Field offset: 0x90
	private int 业与丑上丄丒东与丂; //Field offset: 0x98

	public event Action 丗丁丈丌丞且丕丈世
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	internal Nullable<丐丟不丘丘丐一丗丗> 业万与丏丘丆丆丁下
	{
		internal get { } //Length: 92
	}

	private static GuiApplyersGroup() { }

	public GuiApplyersGroup() { }

	[CompilerGenerated]
	public void add_onSetup(Action 丒丂丐丘丂三丅丐丕) { }

	public override void AddApplyer(GuiApplyer 丘东丑丄丌丂丆专不) { }

	[ContextMenu("Collect Applyers")]
	public override void CollectApplyers() { }

	public override Color GetColor(string 丆万丘丑七专丆七且) { }

	public override string GetLocalizationKey(string 丆万丘丑七专丆七且) { }

	public override Material GetMaterial(string 丆万丘丑七专丆七且) { }

	public override Vector3 GetPosition(string 丆万丘丑七专丆七且) { }

	public override GameObject GetPrefab(string 丆万丘丑七专丆七且, Transform 上丈丛丕丙三丆下丙) { }

	public override string GetPrefabName(string 丆万丘丑七专丆七且) { }

	public override Vector3 GetScale(string 丆万丘丑七专丆七且) { }

	public override Shader GetShader(string 丆万丘丑七专丆七且) { }

	public override string GetSprite(string 丆万丘丑七专丆七且) { }

	public override Texture GetTexture(string 丆万丘丑七专丆七且) { }

	public override void Load() { }

	public override void OnColorApplyerUpdate(GuiColorApplyer 万丛丐世丙丁一三丐) { }

	protected override void OnDestroy() { }

	public override void OnLocalizationApplyerUpdate(GuiLocalizationApplyer 万丛丐世丙丁一三丐) { }

	public override void OnMaterialApplyerUpdate(GuiMaterialApplyer 万丛丐世丙丁一三丐) { }

	public override void OnPositionApplyerUpdate(GuiPositionApplyer 万丛丐世丙丁一三丐) { }

	public override void OnPrefabApplyerUpdate(GuiPrefabApplyer 万丛丐世丙丁一三丐) { }

	public override void OnScaleApplyerUpdate(GuiScaleApplyer 万丛丐世丙丁一三丐) { }

	public override void OnShaderApplyerUpdate(GuiShaderApplyer 万丛丐世丙丁一三丐) { }

	public override void OnSpriteApplyerUpdate(GuiSpriteApplyer 万丛丐世丙丁一三丐) { }

	public override void OnTextureApplyerUpdate(GuiTextureApplyer 万丛丐世丙丁一三丐) { }

	[CompilerGenerated]
	public void remove_onSetup(Action 丒丂丐丘丂三丅丐丕) { }

	public override void Save() { }

	public override bool Setup(string 不下丏丈丆丑丅三与, string 与不丅丌丟上且丄下) { }

	[IteratorStateMachine(typeof(丕丒丈一万丗业丏世))]
	private IEnumerator 丂下下不东丞丟上丛(IEnumerator<丘万世丅丂且万丐丅> 丄丕丟上丅丈不一三, string 不下丏丈丆丑丅三与, string 与不丅丌丟上且丄下, int 东丘丙下一丂丒丙一) { }

	private bool 丆丗丛上丝丆丞下丅(string 不下丏丈丆丑丅三与, string 与不丅丌丟上且丄下) { }

	internal Nullable<丐丟不丘丘丐一丗丗> 丌丗丁丘与东丄三上() { }

	internal static bool 丑丄丐丞且七丏丗丆(string 业丛丈丂丟丑专丛丘) { }

	private static GuiSettings 专丝丗三丘丂丄丘专(string 与丐丒丒与专上丕东) { }

	internal static bool 丗丐七丘丕万丟丞上(string 业丛丈丂丟丑专丛丘) { }

	private T 业丑专万丅业三丁丑(string 业丛丈丂丟丑专丛丘) { }

	internal static bool 业丘世丅不丁丛丄七(string 业丛丈丂丟丑专丛丘) { }

	protected override bool 丝一上世世丑丟丈丞(GuiApplyer 丘东丑丄丌丂丆专不) { }

	private void 丟下丛世七且东七丂(string 业丛丈丂丟丑专丛丘, Nullable<丐丟不丘丘丐一丗丗> 业不丈丒丏上丌丏业, bool 丗且丆东一且丅丂七 = false) { }

}
