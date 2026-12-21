namespace Rilisoft;

public class PrefabHandler
{
	public GameObject _prefab; //Field offset: 0x10
	[SerializeField]
	public string FullPath; //Field offset: 0x18

	public GameObject Prefab
	{
		 get { } //Length: 188
	}

	public bool PrefabIsLoaded
	{
		 get { } //Length: 80
		 set { } //Length: 19
	}

	public string ResourcePath
	{
		 get { } //Length: 11
	}

	public PrefabHandler() { }

	public GameObject get_Prefab() { }

	public bool get_PrefabIsLoaded() { }

	public string get_ResourcePath() { }

	public void set_PrefabIsLoaded(bool 丒丂丐丘丂三丅丐丕) { }

	internal static string 世丏丁丌丁丙丞万世(string 丞丄丄丏丆下专丂丕) { }

}
