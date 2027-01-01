//Type is in global namespace

[ExecuteInEditMode]
public class GuiApplyersGroup : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丛不丛丝丞万专丒丌 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public IEnumerator<七丒下丕丟丌下丗不> load; //Field offset: 0x20
		public GuiApplyersGroup <>4__this; //Field offset: 0x28
		public int generation; //Field offset: 0x30
		public string categoryId; //Field offset: 0x38
		public string subcategoryId; //Field offset: 0x40

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public 丛不丛丝丞万专丒丌(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	internal static Func<string, bool> 七丒丘东丌三丕与丘; //Field offset: 0x0
	private const string 丕不丐丌丈丐东下丘; //Field offset: 0x0
	internal static Func<string, bool> 与丗丑三丌丂世丐丘; //Field offset: 0x8
	internal static Func<string, bool> 下专不万下丒与丑七; //Field offset: 0x10
	[CompilerGenerated]
	private Action 丂七业丝丝不丐三丝; //Field offset: 0x20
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
	private 丐上下丕丛丅东东上 丁丁丌三丑丐丑丏丟; //Field offset: 0x90
	private int 丑与丐万丙丌丞丏丑; //Field offset: 0x98

	public event Action 丂七业丝丝不丐三丝
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	internal Nullable<丆丘七七丟丐丐丘丈> 业一丌丕丗一万东东
	{
		 get { } //Length: 92
	}

	private static GuiApplyersGroup() { }

	public GuiApplyersGroup() { }

	[CompilerGenerated]
	public void add_onSetup(Action 丁丗世下七丒丑丏丒) { }

	public virtual void AddApplyer(GuiApplyer 东丐下丌丗丆丒七七) { }

	[ContextMenu("Collect Applyers")]
	public virtual void CollectApplyers() { }

	public virtual Color GetColor(string 丐丆不丞丕东丂不一) { }

	public virtual string GetLocalizationKey(string 丐丆不丞丕东丂不一) { }

	public virtual Material GetMaterial(string 丐丆不丞丕东丂不一) { }

	public virtual Vector3 GetPosition(string 丐丆不丞丕东丂不一) { }

	public virtual GameObject GetPrefab(string 丐丆不丞丕东丂不一, Transform 丄丝丑东丞丆丈不丞) { }

	public virtual string GetPrefabName(string 丐丆不丞丕东丂不一) { }

	public virtual Vector3 GetScale(string 丐丆不丞丕东丂不一) { }

	public virtual Shader GetShader(string 丐丆不丞丕东丂不一) { }

	public virtual string GetSprite(string 丐丆不丞丕东丂不一) { }

	public virtual Texture GetTexture(string 丐丆不丞丕东丂不一) { }

	public virtual void Load() { }

	public virtual void OnColorApplyerUpdate(GuiColorApplyer 丆丈业丙一丐丟丒丂) { }

	protected virtual void OnDestroy() { }

	public virtual void OnLocalizationApplyerUpdate(GuiLocalizationApplyer 丆丈业丙一丐丟丒丂) { }

	public virtual void OnMaterialApplyerUpdate(GuiMaterialApplyer 丆丈业丙一丐丟丒丂) { }

	public virtual void OnPositionApplyerUpdate(GuiPositionApplyer 丆丈业丙一丐丟丒丂) { }

	public virtual void OnPrefabApplyerUpdate(GuiPrefabApplyer 丆丈业丙一丐丟丒丂) { }

	public virtual void OnScaleApplyerUpdate(GuiScaleApplyer 丆丈业丙一丐丟丒丂) { }

	public virtual void OnShaderApplyerUpdate(GuiShaderApplyer 丆丈业丙一丐丟丒丂) { }

	public virtual void OnSpriteApplyerUpdate(GuiSpriteApplyer 丆丈业丙一丐丟丒丂) { }

	public virtual void OnTextureApplyerUpdate(GuiTextureApplyer 丆丈业丙一丐丟丒丂) { }

	[CompilerGenerated]
	public void remove_onSetup(Action 丁丗世下七丒丑丏丒) { }

	public virtual void Save() { }

	public virtual bool Setup(string 下东上东业丛一业专, string 专丁丞丈丞一不上丌) { }

	protected virtual bool 一万上丐丈丑上业业(GuiApplyer 东丐下丌丗丆丒七七) { }

	internal static bool 丁丗且丞丞东丆丅上(string 丕丐丌丒专东上丈下) { }

	[IteratorStateMachine(typeof(丛不丛丝丞万专丒丌))]
	private IEnumerator 丆丁丝丐且专丛且丈(IEnumerator<七丒下丕丟丌下丗不> 丕与丘与丞丟丈丄丁, string 下东上东业丛一业专, string 专丁丞丈丞一不上丌, int 且三下丁丆丌下丑丞) { }

	internal static bool 与丅丏丕下丁下丞丛(string 丕丐丌丒专东上丈下) { }

	private bool 丏不丛丅丈下专丄丕(string 下东上东业丛一业专, string 专丁丞丈丞一不上丌) { }

	private void 丏世丌丈上丂丟丄与(string 丕丐丌丒专东上丈下, Nullable<丆丘七七丟丐丐丘丈> 丛丆丙丅丅丈丅三不, bool 丘丏丏丌世世三丗丁 = false) { }

	internal Nullable<丆丘七七丟丐丐丘丈> 丑丝丂丘丆三不业世() { }

	private T 丕丑丁上七丁丄专丈(string 丕丐丌丒专东上丈下) { }

	internal static bool 东丗丄专丗丒且丘丏(string 丕丐丌丒专东上丈下) { }

	private static GuiSettings 东丙丕与丘丛丈丆丑(string 丟丞万且万丁丏不不) { }

}
