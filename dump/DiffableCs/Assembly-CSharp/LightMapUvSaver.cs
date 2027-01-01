//Type is in global namespace

public class LightMapUvSaver : MonoBehaviour
{
	public class MeshRenderWithName
	{
		public int lmIndex; //Field offset: 0x10
		public string name; //Field offset: 0x18
		public string parentName; //Field offset: 0x20
		public int siblingIndex; //Field offset: 0x28
		public Vector4 uvTiling; //Field offset: 0x2C

		public MeshRenderWithName() { }

	}

	public List<MeshRenderWithName> meshRenderersToSave; //Field offset: 0x20
	private List<MeshRenderer> 丄丝丅丂丟东一世丄; //Field offset: 0x28
	public Texture2D[] oldLightmaps; //Field offset: 0x30

	public LightMapUvSaver() { }

	private MeshRenderer 世丂丒与丘丈专丁丑(string 丐丆不丞丕东丂不一, int 丅三丌业丅不丞不丒, string 七东且七与丘丗丂丛) { }

	private void 业丘丅丙下丛丈丑丂() { }

	private void 东丙丆不丑丐丄七七() { }

}
