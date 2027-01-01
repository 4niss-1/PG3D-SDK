//Type is in global namespace

[ExecuteInEditMode]
public class FortCameraAnimator : MonoBehaviour
{
	public class LookPoint
	{
		[Header("Взять позицию камеры из слота")]
		public bool getCameraPos; //Field offset: 0x10
		[Header("Для оверрайда анимации слота")]
		public string overrideItemName; //Field offset: 0x18
		public FortItemGroupType parentSlot; //Field offset: 0x20
		public Vector3 pos; //Field offset: 0x24
		[Header("Для превью")]
		public bool Preview; //Field offset: 0x30
		[Header("Параметры слота")]
		public Quaternion rot; //Field offset: 0x34
		[Header("Присвоить текущую позицию камеры слоту")]
		public bool setCameraPos; //Field offset: 0x44
		public FortItemGroupType slot; //Field offset: 0x48
		[Header("Имя(не обязательно)")]
		public string slotName; //Field offset: 0x50

		public LookPoint() { }

	}

	public Camera animCamera; //Field offset: 0x20
	[Header("Время перелета в секундах")]
	public float animTime; //Field offset: 0x28
	[HideInInspector]
	public bool isAnimated; //Field offset: 0x2C
	[Header("Список точек обзора")]
	public List<LookPoint> LookPoints; //Field offset: 0x30
	private float 上丈丝世下世丞七丐; //Field offset: 0x38
	private Vector3 丆丞丂东七丘丛丕丆; //Field offset: 0x3C
	private Quaternion 丘与与丒与丐丘东丅; //Field offset: 0x48
	private Vector3 世世上世东不丘丗丞; //Field offset: 0x58
	private Quaternion 下且丘七下丞不丙业; //Field offset: 0x64
	[Header("Параметры анимации")]
	public AnimationCurve moveSpeed; //Field offset: 0x78
	public AnimationCurve moveY; //Field offset: 0x80

	public FortCameraAnimator() { }

	public void GoTo(FortItemGroupType 丝丄丅丏丕七丏丙与, string 丄丛丏世丛丂且且丈 = "") { }

	public void OnCenter() { }

	private void Update() { }

	private LookPoint 丅世世不丗丏下丁丗(FortItemGroupType 丝丄丅丏丕七丏丙与, string 丄丛丏世丛丂且且丈 = "") { }

	private void 丞丁东丏丑丐丐丞丁() { }

}
