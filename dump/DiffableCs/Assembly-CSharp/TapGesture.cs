//Type is in global namespace

internal class TapGesture : BaseGesture
{
	[SerializeField]
	private float maxTapTime; //Field offset: 0x78
	[SerializeField]
	private float maxDistance; //Field offset: 0x7C
	private float 丅丁丗丞且丐业业丗; //Field offset: 0x80

	public TapGesture() { }

	protected virtual void 丂丌丁丟三丂丐与丅(Touch 东万丗上下丂丏与专) { }

	protected virtual void 丒上丅丈专丟三东丑(Touch 东万丗上下丂丏与专) { }

	protected override void 丕与丐丆丗丂且世丈(Touch 东万丗上下丂丏与专) { }

}
