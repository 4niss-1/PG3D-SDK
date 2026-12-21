//Type is in global namespace

public class HitBox : MonoBehaviour
{
	internal enum 丆上丟专丒一丄下与 : int
	{
		None = 0,
		Body = 1,
		Head = 2,
		Arm = 3,
		Leg = 4,
	}

	[SerializeField]
	internal 丆上丟专丒一丄下与 bodyPart; //Field offset: 0x20
	[SerializeField]
	internal MonoBehaviour owner; //Field offset: 0x28
	[SerializeField]
	private bool isTargetingCollider; //Field offset: 0x30
	[CompilerGenerated]
	private 专东与丐丛丈丌丏丙 <上七丏丑丄万丆丌丆>k__BackingField; //Field offset: 0x38

	internal 专东与丐丛丈丌丏丙 一丁世下专丄丅丆丅
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public HitBox() { }

	private void Awake() { }

	private void OnDestroy() { }

	[CompilerGenerated]
	private void 丆丛一与东丘丙丘丄(专东与丐丛丈丌丏丙 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal 专东与丐丛丈丌丏丙 三丄丛丑丁丄且三丙() { }

	internal static 专东与丐丛丈丌丏丙 三丘七丏丐丏丌丟丏(Collider 业丈丈一丌丌丘三丑) { }

	internal static 丆上丟专丒一丄下与 下丞世七且丈业与且(Collider 业丈丈一丌丌丘三丑) { }

}
