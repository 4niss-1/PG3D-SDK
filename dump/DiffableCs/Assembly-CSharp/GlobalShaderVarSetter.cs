//Type is in global namespace

[ExecuteInEditMode]
public class GlobalShaderVarSetter : MonoBehaviour
{
	public class FloatShaderVariable
	{
		public string VariableName; //Field offset: 0x10
		public float Float; //Field offset: 0x18

		public FloatShaderVariable() { }

		public void 专上丌丕与七东丞七() { }

	}

	public class TextureShaderVariable
	{
		public string VariableName; //Field offset: 0x10
		public Texture2D Texture; //Field offset: 0x18

		public TextureShaderVariable() { }

		public void 专上丌丕与七东丞七() { }

	}

	public class VectorShaderVariable
	{
		public string VariableName; //Field offset: 0x10
		public Vector4 Vector; //Field offset: 0x18

		public VectorShaderVariable() { }

		public void 专上丌丕与七东丞七() { }

	}

	private static GlobalKeyword 丆东不丒七丑业上丏; //Field offset: 0x0
	public bool StartOnly; //Field offset: 0x20
	public VectorShaderVariable[] VectorVariables; //Field offset: 0x28
	public TextureShaderVariable[] TextureVariables; //Field offset: 0x30
	public FloatShaderVariable[] FloatVariables; //Field offset: 0x38

	public GlobalShaderVarSetter() { }

	private void Start() { }

	private void Update() { }

	private void 丄丞丈丝与丁且丁丒() { }

}
