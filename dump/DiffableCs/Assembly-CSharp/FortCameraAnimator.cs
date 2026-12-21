//Type is in global namespace

[ExecuteInEditMode]
public class FortCameraAnimator : MonoBehaviour
{
	internal class LookPoint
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
	private float 丈上丅万丟与丏丄丞; //Field offset: 0x38
	private Vector3 丑丄上丌丁不业丑不; //Field offset: 0x3C
	private Quaternion 丂丁业丘丑丂丈七上; //Field offset: 0x48
	private Vector3 丟丂丌专世丌丞丈一; //Field offset: 0x58
	private Quaternion 丆三且且万丑丁专丅; //Field offset: 0x64
	[Header("Параметры анимации")]
	public AnimationCurve moveSpeed; //Field offset: 0x78
	public AnimationCurve moveY; //Field offset: 0x80

	public FortCameraAnimator() { }

	public void GoTo(FortItemGroupType 丟丈业一东世上七丐, string 丂丏丙丛丈一不丅上 = "") { }

	public void OnCenter() { }

	private void Update() { }

	private void 与万丅且世丅不丞专() { }

	private LookPoint 丙七丁丐丆下专丒万(FortItemGroupType 丟丈业一东世上七丐, string 丂丏丙丛丈一不丅上 = "") { }

}
