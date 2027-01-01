//Type is in global namespace

[RequireComponent(typeof(Renderer))]
internal sealed class PlatformDependentMaterial : PlatformDependent
{
	[SerializeField]
	private Material[] MobileMats; //Field offset: 0x28
	[SerializeField]
	private Material[] PCMats; //Field offset: 0x30
	private Renderer 世丐不世不东万丘丈; //Field offset: 0x38

	public PlatformDependentMaterial() { }

	public override void Apply(bool 丘万丝丟三丆与丆丏) { }

	private void OnValidate() { }

	private void 专丆丙丗丏下三专业(Material[] 丏丈三不丌丄丘丘世) { }

}
