//Type is in global namespace

[ExecuteInEditMode]
public class GlobalShaderVarSetter : MonoBehaviour
{
	internal class FloatShaderVariable
	{
		public string VariableName; //Field offset: 0x10
		public float Float; //Field offset: 0x18

		public FloatShaderVariable() { }

		public void 万下丈丈丈丕丒七与() { }

	}

	internal class TextureShaderVariable
	{
		public string VariableName; //Field offset: 0x10
		public Texture2D Texture; //Field offset: 0x18

		public TextureShaderVariable() { }

		public void 万下丈丈丈丕丒七与() { }

	}

	internal class VectorShaderVariable
	{
		public string VariableName; //Field offset: 0x10
		public Vector4 Vector; //Field offset: 0x18

		public VectorShaderVariable() { }

		public void 万下丈丈丈丕丒七与() { }

	}

	private static GlobalKeyword 丗丟万丛丘世丈业且; //Field offset: 0x0
	public bool StartOnly; //Field offset: 0x20
	public VectorShaderVariable[] VectorVariables; //Field offset: 0x28
	public TextureShaderVariable[] TextureVariables; //Field offset: 0x30
	public FloatShaderVariable[] FloatVariables; //Field offset: 0x38

	public GlobalShaderVarSetter() { }

	private void Start() { }

	private void Update() { }

	private void 丗七业丕丛丗丑丂东() { }

}
