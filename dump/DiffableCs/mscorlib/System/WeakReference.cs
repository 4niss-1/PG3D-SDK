namespace System;

[ComVisible(True)]
public class WeakReference : ISerializable
{
	private bool isLongReference; //Field offset: 0x10
	private GCHandle gcHandle; //Field offset: 0x18

	public virtual bool IsAlive
	{
		 get { } //Length: 34
	}

	public virtual object Target
	{
		 get { } //Length: 57
		 set { } //Length: 95
	}

	public virtual bool TrackResurrection
	{
		 get { } //Length: 5
	}

	protected WeakReference() { }

	public WeakReference(object target) { }

	public WeakReference(object target, bool trackResurrection) { }

	protected WeakReference(SerializationInfo info, StreamingContext context) { }

	private void AllocateHandle(object target) { }

	protected override void Finalize() { }

	public virtual bool get_IsAlive() { }

	public virtual object get_Target() { }

	public virtual bool get_TrackResurrection() { }

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	public virtual void set_Target(object value) { }

}
