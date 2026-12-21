//Type is in global namespace

[ExecuteInEditMode]
internal sealed class WeaponChargeUpdaterWorldSpace : PGBehaviour
{
	[Header("Настройки выключаемых объектов")]
	[SerializeField]
	[Tooltip("используется ли массив объектов (плашка с лампочкой и т.д)")]
	private bool useMassive; //Field offset: 0x50
	[SerializeField]
	private bool isActivateOnlyCurrentObjects; //Field offset: 0x51
	[SerializeField]
	private bool invert; //Field offset: 0x52
	[SerializeField]
	[Tooltip("сам массив объектов")]
	private GameObject[] progressObjects; //Field offset: 0x58
	[Header("Настройки параметров шейдера")]
	[SerializeField]
	[Tooltip("используется ли бар (полоска, шкала)")]
	private bool useBar; //Field offset: 0x60
	[Range(0, 1)]
	[SerializeField]
	private float editorSimulationValue; //Field offset: 0x64
	[SerializeField]
	[Tooltip("сам бар (MeshRenderer, у которого в материале должно быть обязательно свойство _CutOut, по аналогии с AmmoUpdaterWorldSpace)")]
	private Renderer bar; //Field offset: 0x68
	[SerializeField]
	private string barPropertyName; //Field offset: 0x70
	[SerializeField]
	[Tooltip("плавно ли меняется значение бара")]
	private bool smoothBarChange; //Field offset: 0x78
	[SerializeField]
	[Tooltip("скорость, с которой увеличивается шкала бара")]
	private float fillUpSpeed; //Field offset: 0x7C
	[SerializeField]
	[Tooltip("скорость, с которой уменьшается шкала бара")]
	private float fillDownSpeed; //Field offset: 0x80
	private WeaponSounds 东丗东丘丝丙丟丆丆; //Field offset: 0x88

	public WeaponChargeUpdaterWorldSpace() { }

	private void Awake() { }

	private void Update() { }

	private void 世与丙上业丙丁丅丟(float 东三丙东不七丏丆丘) { }

	private void 丝丂万上丄万丑下丈(float 东三丙东不七丏丆丘) { }

}
