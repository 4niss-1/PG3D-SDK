namespace Rilisoft;

internal class GroundPetEngine : PetEngine
{
	private class PetMoveToOwnerState : 丄丅丐丒丙一丙三万<丘丌丁丏东丞丆丅丂, 丘丌丁丏东丞丆丅丂>
	{
		private GroundPetEngine ctx; //Field offset: 0x20

		internal PetMoveToOwnerState(PetEngine context) { }

		public virtual void Out(丘丌丁丏东丞丆丅丂 toState) { }

		public virtual void Update() { }

	}

	private class PetMoveToTargetState : 丄丅丐丒丙一丙三万<丘丌丁丏东丞丆丅丂, 丘丌丁丏东丞丆丅丂>
	{
		private GroundPetEngine ctx; //Field offset: 0x20

		internal PetMoveToTargetState(PetEngine context) { }

		public virtual void In(丘丌丁丏东丞丆丅丂 fromState) { }

		public virtual void Out(丘丌丁丏东丞丆丅丂 toState) { }

		public virtual void Update() { }

	}

	[丟世世三下一七丆丄]
	private NavMeshAgent Nma; //Field offset: 0x238
	public NavMeshPath Path; //Field offset: 0x240

	internal virtual bool CanMoveToPlayer
	{
		internal get { } //Length: 820
	}

	private bool CanTeleportToTarget
	{
		private get { } //Length: 1191
	}

	internal virtual Vector3 MovePosition
	{
		internal get { } //Length: 198
	}

	protected virtual 丄丅丐丒丙一丙三万<丘丌丁丏东丞丆丅丂, 丘丌丁丏东丞丆丅丂> MoveToOwnerState
	{
		 get { } //Length: 277
	}

	protected virtual 丄丅丐丒丙一丙三万<丘丌丁丏东丞丆丅丂, 丘丌丁丏东丞丆丅丂> MoveToTargetState
	{
		 get { } //Length: 277
	}

	public GroundPetEngine() { }

	protected virtual void Awake() { }

	internal virtual bool get_CanMoveToPlayer() { }

	private bool get_CanTeleportToTarget() { }

	internal virtual Vector3 get_MovePosition() { }

	protected virtual 丄丅丐丒丙一丙三万<丘丌丁丏东丞丆丅丂, 丘丌丁丏东丞丆丅丂> get_MoveToOwnerState() { }

	protected virtual 丄丅丐丒丙一丙三万<丘丌丁丏东丞丆丅丂, 丘丌丁丏东丞丆丅丂> get_MoveToTargetState() { }

	public virtual void StopEngine() { }

	protected virtual void WarpToOwner() { }

}
