namespace Newtonsoft.Json.Linq;

[Nullable(0)]
[NullableContext(1)]
internal class JValue : JToken, IEquatable<JValue>, IFormattable, IComparable, IComparable<JValue>, IConvertible
{
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	private class JValueDynamicProxy
	{

		public JValueDynamicProxy() { }

		public override bool TryBinaryOperation(JValue instance, BinaryOperationBinder binder, object arg, out object result) { }

		public override bool TryConvert(JValue instance, ConvertBinder binder, out object result) { }

	}

	private JTokenType _valueType; //Field offset: 0x30
	[Nullable(2)]
	private object _value; //Field offset: 0x38

	public override bool HasValues
	{
		 get { } //Length: 3
	}

	public override JTokenType Type
	{
		 get { } //Length: 4
	}

	[Nullable(2)]
	public object Value
	{
		[NullableContext(2)]
		 get { } //Length: 5
	}

	[NullableContext(2)]
	internal JValue(object value, JTokenType type) { }

	public JValue(JValue other) { }

	[NullableContext(2)]
	public JValue(object value) { }

	internal override JToken CloneToken() { }

	[NullableContext(2)]
	internal static int Compare(JTokenType valueType, object objA, object objB) { }

	private static int CompareBigInteger(BigInteger i1, object i2) { }

	private static int CompareFloat(object objA, object objB) { }

	public int CompareTo(JValue obj) { }

	public static JValue CreateComment(string value) { }

	public static JValue CreateNull() { }

	public static JValue CreateUndefined() { }

	public override bool Equals(object obj) { }

	[NullableContext(2)]
	public bool Equals(JValue other) { }

	public override bool get_HasValues() { }

	public override JTokenType get_Type() { }

	[NullableContext(2)]
	public object get_Value() { }

	public override int GetHashCode() { }

	protected override DynamicMetaObject GetMetaObject(Expression parameter) { }

	private static JTokenType GetStringValueType(Nullable<JTokenType> current) { }

	[NullableContext(2)]
	private static JTokenType GetValueType(Nullable<JTokenType> current, object value) { }

	[NullableContext(2)]
	private static bool Operation(ExpressionType operation, object objA, object objB, out object result) { }

	private int System.IComparable.CompareTo(object obj) { }

	private TypeCode System.IConvertible.GetTypeCode() { }

	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	private decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	private object System.IConvertible.ToType(Type conversionType, IFormatProvider provider) { }

	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	public string ToString(string format, IFormatProvider formatProvider) { }

	public string ToString(IFormatProvider formatProvider) { }

	public override string ToString() { }

	private static bool ValuesEquals(JValue v1, JValue v2) { }

	public override void WriteTo(JsonWriter writer, JsonConverter[] converters) { }

}
