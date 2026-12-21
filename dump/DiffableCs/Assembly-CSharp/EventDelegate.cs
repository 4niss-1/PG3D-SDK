//Type is in global namespace

public class EventDelegate
{
	internal class Parameter
	{
		public object obj; //Field offset: 0x10
		public string field; //Field offset: 0x18
		private object mValue; //Field offset: 0x20
		public Type expectedType; //Field offset: 0x28
		public bool cached; //Field offset: 0x30
		public PropertyInfo propInfo; //Field offset: 0x38
		public FieldInfo fieldInfo; //Field offset: 0x40

		public Type type
		{
			 get { } //Length: 172
		}

		public object value
		{
			 get { } //Length: 611
			 set { } //Length: 13
		}

		public Parameter() { }

		public Parameter(object 丅丆丏丄七丂丑世七, string 丄丟专东丄丆三丈三) { }

		public Parameter(object 东万丝丗东丏七丅丆) { }

		public Type get_type() { }

		public object get_value() { }

		public void set_value(object 丒丂丐丘丂三丅丐丕) { }

	}

	internal sealed class 专不业丘万万下丅丕 : MulticastDelegate
	{

		public 专不业丘万万下丅丕(object 丄丁丆业专世丛三且, IntPtr 万且丝丅丝专与世丕) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 与丅丞专丆丈丄且丞, object 丄丁丆业专世丛三且) { }

		public override void EndInvoke(IAsyncResult 丁丆丑丝丟丑丄丞丒) { }

		public override void Invoke() { }

	}

	private static int s_Hash; //Field offset: 0x0
	[SerializeField]
	private MonoBehaviour mTarget; //Field offset: 0x10
	[SerializeField]
	private string mMethodName; //Field offset: 0x18
	[SerializeField]
	private Parameter[] mParameters; //Field offset: 0x20
	public bool oneShot; //Field offset: 0x28
	private 专不业丘万万下丅丕 mCachedCallback; //Field offset: 0x30
	private bool mRawDelegate; //Field offset: 0x38
	private bool mCached; //Field offset: 0x39
	private MethodInfo mMethod; //Field offset: 0x40
	private ParameterInfo[] mParameterInfos; //Field offset: 0x48
	private Object[] mArgs; //Field offset: 0x50

	public bool isEnabled
	{
		 get { } //Length: 201
	}

	public bool isValid
	{
		 get { } //Length: 151
	}

	public string methodName
	{
		 get { } //Length: 5
		 set { } //Length: 102
	}

	public Parameter[] parameters
	{
		 get { } //Length: 42
	}

	public MonoBehaviour target
	{
		 get { } //Length: 5
		 set { } //Length: 102
	}

	private static EventDelegate() { }

	public EventDelegate(MonoBehaviour 丗丛与丝丂丟业上丗, string 丈上丁丛不丘丅丈七) { }

	public EventDelegate() { }

	public EventDelegate(专不业丘万万下丅丕 丅丟丆东丝丆丈丌丛) { }

	public virtual bool Equals(object 丅丆丏丄七丂丑世七) { }

	public bool get_isEnabled() { }

	public bool get_isValid() { }

	public string get_methodName() { }

	public Parameter[] get_parameters() { }

	public MonoBehaviour get_target() { }

	public virtual int GetHashCode() { }

	public static bool Remove(List<EventDelegate> 且七且丄上丌丂上东, 专不业丘万万下丅丕 与丅丞专丆丈丄且丞) { }

	public static bool Remove(List<EventDelegate> 且七且丄上丌丂上东, EventDelegate 丒丒丟丈专丕丂业与) { }

	public void set_methodName(string 丒丂丐丘丂三丅丐丕) { }

	public void set_target(MonoBehaviour 丒丂丐丘丂三丅丐丕) { }

	public virtual string ToString() { }

	public static void 一丟丄丂丅丘丈世丌(List<EventDelegate> 且七且丄上丌丂上东) { }

	public bool 一丟丄丂丅丘丈世丌() { }

	private static string 丁丂上东东下丂丑丂(专不业丘万万下丅丕 与丅丞专丆丈丄且丞) { }

	private void 丂丞丕不七丌丒且专() { }

	private void 万下丈丈丈丕丒七与(专不业丘万万下丅丕 丅丟丆东丝丆丈丌丛) { }

	public static EventDelegate 万下丈丈丈丕丒七与(List<EventDelegate> 且七且丄上丌丂上东, 专不业丘万万下丅丕 与丅丞专丆丈丄且丞) { }

	public static void 万下丈丈丈丕丒七与(List<EventDelegate> 且七且丄上丌丂上东, EventDelegate 丛业丏丝东与丟丅丆) { }

	public void 万下丈丈丈丕丒七与(MonoBehaviour 丗丛与丝丂丟业上丗, string 丈上丁丛不丘丅丈七) { }

	public void 丌不丁丏丂丟不丌下() { }

	public static bool 丐丛丝与东一东丐丒(List<EventDelegate> 且七且丄上丌丂上东) { }

	private static bool 丐丛丝与东一东丐丒(专不业丘万万下丅丕 与丅丞专丆丈丄且丞) { }

	public static EventDelegate 丟上一丗下丐业下丑(List<EventDelegate> 且七且丄上丌丂上东, 专不业丘万万下丅丕 与丅丞专丆丈丄且丞) { }

	public static EventDelegate 丟上一丗下丐业下丑(List<EventDelegate> 且七且丄上丌丂上东, 专不业丘万万下丅丕 与丅丞专丆丈丄且丞, bool 丘丂丟丁丄丆丒三丁) { }

	public static void 丟上一丗下丐业下丑(List<EventDelegate> 且七且丄上丌丂上东, EventDelegate 丒丒丟丈专丕丂业与) { }

	public static void 丟上一丗下丐业下丑(List<EventDelegate> 且七且丄上丌丂上东, EventDelegate 丒丒丟丈专丕丂业与, bool 丘丂丟丁丄丆丒三丁) { }

}
