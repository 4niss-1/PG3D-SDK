//Type is in global namespace

internal sealed class OneSidedColliderForEnemies : PGBehaviour
{
	[Tooltip("Направление, с которого разрешено проходить через коллайдер (например, внутренняя сторона портала).")]
	public Vector3 allowedDirection; //Field offset: 0x50
	private Collider 世丈与丂丙丟丁丆专; //Field offset: 0x60

	public OneSidedColliderForEnemies() { }

	private void Awake() { }

	private void OnTriggerEnter(Collider 丆丘丒丘与丝丗丗万) { }

}
