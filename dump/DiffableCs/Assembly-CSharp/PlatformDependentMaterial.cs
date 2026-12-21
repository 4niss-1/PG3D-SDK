//Type is in global namespace

[RequireComponent(typeof(Renderer))]
internal sealed class PlatformDependentMaterial : PlatformDependent
{
	[SerializeField]
	private Material[] MobileMats; //Field offset: 0x28
	[SerializeField]
	private Material[] PCMats; //Field offset: 0x30
	private Renderer 丗丛与丝丂丟业上丗; //Field offset: 0x38

	public PlatformDependentMaterial() { }

	public virtual void Apply(bool 三上万丆下丂丂上丛) { }

	private void OnValidate() { }

	private void 丟丗丑丘丝丛上丌不(Material[] 且丝七世七一上业东) { }

}
