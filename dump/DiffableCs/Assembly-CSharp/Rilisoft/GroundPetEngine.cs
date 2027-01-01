namespace Rilisoft;

internal class GroundPetEngine : PetEngine
{
	private class PetMoveToOwnerState
	{
		private GroundPetEngine ctx; //Field offset: 0x20

		internal PetMoveToOwnerState(PetEngine context) { }

		public override void Out(东丞且丗与丗丆丏不 toState) { }

		public override void Update() { }

	}

	private class PetMoveToTargetState
	{
		private GroundPetEngine ctx; //Field offset: 0x20

		internal PetMoveToTargetState(PetEngine context) { }

		public override void In(东丞且丗与丗丆丏不 fromState) { }

		public override void Out(东丞且丗与丗丆丏不 toState) { }

		public override void Update() { }

	}

	[三且丅丄专丈且丂丂]
	private NavMeshAgent Nma; //Field offset: 0x238
	public NavMeshPath Path; //Field offset: 0x240

	internal override bool CanMoveToPlayer
	{
		 get { } //Length: 820
	}

	private bool CanTeleportToTarget
	{
		 get { } //Length: 1191
	}

	internal override Vector3 MovePosition
	{
		 get { } //Length: 198
	}

	protected override 丝丌七上丘万万丕丗<东丞且丗与丗丆丏不, 东丞且丗与丗丆丏不> MoveToOwnerState
	{
		 get { } //Length: 277
	}

	protected override 丝丌七上丘万万丕丗<东丞且丗与丗丆丏不, 东丞且丗与丗丆丏不> MoveToTargetState
	{
		 get { } //Length: 277
	}

	public GroundPetEngine() { }

	protected override void Awake() { }

	internal override bool get_CanMoveToPlayer() { }

	private bool get_CanTeleportToTarget() { }

	internal override Vector3 get_MovePosition() { }

	protected override 丝丌七上丘万万丕丗<东丞且丗与丗丆丏不, 东丞且丗与丗丆丏不> get_MoveToOwnerState() { }

	protected override 丝丌七上丘万万丕丗<东丞且丗与丗丆丏不, 东丞且丗与丗丆丏不> get_MoveToTargetState() { }

	public override void StopEngine() { }

	protected override void WarpToOwner() { }

}
