namespace UnityEngine.EventSystems;

[AddComponentMenu("Event/Physics Raycaster")]
[RequireComponent(typeof(Camera))]
public class PhysicsRaycaster : BaseRaycaster
{
	private class RaycastHitComparer : IComparer<RaycastHit>
	{
		public static RaycastHitComparer instance; //Field offset: 0x0

		private static RaycastHitComparer() { }

		public RaycastHitComparer() { }

		public int Compare(RaycastHit x, RaycastHit y) { }

	}

	protected const int kNoEventMaskSet; //Field offset: 0x0
	protected Camera m_EventCamera; //Field offset: 0x28
	[SerializeField]
	protected LayerMask m_EventMask; //Field offset: 0x30
	[SerializeField]
	protected int m_MaxRayIntersections; //Field offset: 0x34
	protected int m_LastMaxRayIntersections; //Field offset: 0x38
	private RaycastHit[] m_Hits; //Field offset: 0x40

	public virtual int depth
	{
		 get { } //Length: 177
	}

	public override Camera eventCamera
	{
		 get { } //Length: 200
	}

	public LayerMask eventMask
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public int finalEventMask
	{
		 get { } //Length: 187
	}

	public int maxRayIntersections
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	protected PhysicsRaycaster() { }

	protected bool ComputeRayAndDistance(PointerEventData eventData, ref Ray ray, ref int eventDisplayIndex, ref float distanceToClipPlane) { }

	public virtual int get_depth() { }

	public override Camera get_eventCamera() { }

	public LayerMask get_eventMask() { }

	public int get_finalEventMask() { }

	public int get_maxRayIntersections() { }

	public override void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList) { }

	public void set_eventMask(LayerMask value) { }

	public void set_maxRayIntersections(int value) { }

}
