namespace MTAssets.SkinnedMeshCombiner;

[AddComponentMenu(null)]
[ExecuteInEditMode]
public class CombinedMeshesManager : MonoBehaviour
{
	public enum 丗三下丏万上三丅丙
	{
		OneMeshPerMaterial = 0,
		AllInOne = 1,
		JustMaterialColors = 2,
		OnlyAnima2dMeshes = 3,
	}

	[HideInInspector]
	public GameObject rootGameObject; //Field offset: 0x20
	[HideInInspector]
	public 丗三下丏万上三丅丙 mergeMethodUsed; //Field offset: 0x28
	[HideInInspector]
	public GameObject resultOfConversionToStaticMesh; //Field offset: 0x30
	[HideInInspector]
	public SkinnedMeshRenderer[] sourceMeshes; //Field offset: 0x38

	public CombinedMeshesManager() { }

}
