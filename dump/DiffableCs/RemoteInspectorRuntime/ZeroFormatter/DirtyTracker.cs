namespace ZeroFormatter;

internal class DirtyTracker
{
	private sealed class NullDirtyTracker : DirtyTracker
	{

		public override bool IsDirty
		{
			 get { } //Length: 3
		}

		public NullDirtyTracker() { }

		public override DirtyTracker CreateChild() { }

		public override void Dirty() { }

		public override bool get_IsDirty() { }

	}

	public static readonly DirtyTracker NullTracker; //Field offset: 0x0
	private readonly DirtyTracker parent; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsDirty>k__BackingField; //Field offset: 0x18

	public virtual bool IsDirty
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private static DirtyTracker() { }

	public DirtyTracker() { }

	private DirtyTracker(DirtyTracker parent) { }

	public virtual DirtyTracker CreateChild() { }

	public virtual void Dirty() { }

	[CompilerGenerated]
	public virtual bool get_IsDirty() { }

	[CompilerGenerated]
	private void set_IsDirty(bool value) { }

}
