//Type is in global namespace

public class EventDelegate
{
	public class Parameter
	{
		public Object obj; //Field offset: 0x10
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

		public Parameter(Object 丛且丈丕丅上下世不, string 丗一丙专与不丈丌丕) { }

		public Parameter(object 丝丁万丒七丄丈七丙) { }

		public Type get_type() { }

		public object get_value() { }

		public void set_value(object 丁丗世下七丒丑丏丒) { }

	}

	public delegate 丞丙丆且丁东七丛七
	{

		public 丞丙丆且丁东七丛七(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke() { }

	}

	private static int s_Hash; //Field offset: 0x0
	[SerializeField]
	private MonoBehaviour mTarget; //Field offset: 0x10
	[SerializeField]
	private string mMethodName; //Field offset: 0x18
	[SerializeField]
	private Parameter[] mParameters; //Field offset: 0x20
	public bool oneShot; //Field offset: 0x28
	private 丞丙丆且丁东七丛七 mCachedCallback; //Field offset: 0x30
	private bool mRawDelegate; //Field offset: 0x38
	private bool mCached; //Field offset: 0x39
	private MethodInfo mMethod; //Field offset: 0x40
	private ParameterInfo[] mParameterInfos; //Field offset: 0x48
	private object[] mArgs; //Field offset: 0x50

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

	public EventDelegate(MonoBehaviour 世丐不世不东万丘丈, string 丑丛丆丐万专业一丟) { }

	public EventDelegate() { }

	public EventDelegate(丞丙丆且丁东七丛七 三丒丕与且丗与下丏) { }

	public override bool Equals(object 丛且丈丕丅上下世不) { }

	public bool get_isEnabled() { }

	public bool get_isValid() { }

	public string get_methodName() { }

	public Parameter[] get_parameters() { }

	public MonoBehaviour get_target() { }

	public override int GetHashCode() { }

	public static bool Remove(List<EventDelegate> 丛东世三下丝丅丈丈, EventDelegate 世一丌三丕丌丌丆丑) { }

	public static bool Remove(List<EventDelegate> 丛东世三下丝丅丈丈, 丞丙丆且丁东七丛七 丈七丅丌业丏丒丑不) { }

	public void set_methodName(string 丁丗世下七丒丑丏丒) { }

	public void set_target(MonoBehaviour 丁丗世下七丒丑丏丒) { }

	public override string ToString() { }

	public static void 一丘丘丝丛丌七世一(List<EventDelegate> 丛东世三下丝丅丈丈, EventDelegate 世一丌三丕丌丌丆丑, bool 丅丈上丘七一丏业丟) { }

	public static EventDelegate 一丘丘丝丛丌七世一(List<EventDelegate> 丛东世三下丝丅丈丈, 丞丙丆且丁东七丛七 丈七丅丌业丏丒丑不, bool 丅丈上丘七一丏业丟) { }

	public static EventDelegate 一丘丘丝丛丌七世一(List<EventDelegate> 丛东世三下丝丅丈丈, 丞丙丆且丁东七丛七 丈七丅丌业丏丒丑不) { }

	public static void 一丘丘丝丛丌七世一(List<EventDelegate> 丛东世三下丝丅丈丈, EventDelegate 世一丌三丕丌丌丆丑) { }

	public void 丆业丆丛且丄东丛丑() { }

	private void 丈丞丕与丆丈丝下万() { }

	public static bool 丒且丛且丏上上丙三(List<EventDelegate> 丛东世三下丝丅丈丈) { }

	private static bool 丒且丛且丏上上丙三(丞丙丆且丁东七丛七 丈七丅丌业丏丒丑不) { }

	public static EventDelegate 专上丌丕与七东丞七(List<EventDelegate> 丛东世三下丝丅丈丈, 丞丙丆且丁东七丛七 丈七丅丌业丏丒丑不) { }

	public static void 专上丌丕与七东丞七(List<EventDelegate> 丛东世三下丝丅丈丈, EventDelegate 丂丛业丒专丂业七七) { }

	private void 专上丌丕与七东丞七(丞丙丆且丁东七丛七 三丒丕与且丗与下丏) { }

	public void 专上丌丕与七东丞七(MonoBehaviour 世丐不世不东万丘丈, string 丑丛丆丐万专业一丟) { }

	public static void 丘万丌下专丁丟丙丂(List<EventDelegate> 丛东世三下丝丅丈丈) { }

	public bool 丘万丌下专丁丟丙丂() { }

	private static string 丛丝丗丅且三且一三(丞丙丆且丁东七丛七 丈七丅丌业丏丒丑不) { }

}
