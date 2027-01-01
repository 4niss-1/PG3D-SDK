namespace UnityEngine.UIElements;

[MovedFrom(True, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
public class PopupField`1
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		public T item; //Field offset: 0x0
		public PopupField<T> <>4__this; //Field offset: 0x0

		public <>c__DisplayClass27_0() { }

		internal void <AddMenuItems>b__0() { }

	}

	internal static readonly BindingId indexProperty; //Field offset: 0x0
	public static readonly string ussClassName; //Field offset: 0x0
	public static readonly string labelUssClassName; //Field offset: 0x0
	public static readonly string inputUssClassName; //Field offset: 0x0
	private int m_Index; //Field offset: 0x0

	[CreateProperty]
	public int index
	{
		 get { } //Length: 9
		 set { } //Length: 258
	}

	public override T value
	{
		 get { } //Length: 38
		 set { } //Length: 234
	}

	private static PopupField`1() { }

	public PopupField`1(string label = null) { }

	internal override void AddMenuItems(AbstractGenericMenu menu) { }

	private void ChangeValueFromMenu(T menuItem) { }

	public int get_index() { }

	public override T get_value() { }

	internal override string GetListItemToDisplay(T value) { }

	internal override string GetValueToDisplay() { }

	public void set_index(int value) { }

	public override void set_value(T value) { }

	public override void SetValueWithoutNotify(T newValue) { }

}
