namespace Newtonsoft.Json.Linq;

[Nullable(0)]
[NullableContext(2)]
public class JValue : JToken, IEquatable<JValue>, IFormattable, IComparable, IComparable<JValue>, IConvertible
{
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	[NullableContext(1)]
	private class JValueDynamicProxy
	{

		public JValueDynamicProxy() { }

		public override bool TryBinaryOperation(JValue instance, BinaryOperationBinder binder, object arg, out object result) { }

		public override bool TryConvert(JValue instance, ConvertBinder binder, out object result) { }

	}

	private JTokenType _valueType; //Field offset: 0x30
	private object _value; //Field offset: 0x38

	public override bool HasValues
	{
		 get { } //Length: 3
	}

	public override JTokenType Type
	{
		 get { } //Length: 4
	}

	public object Value
	{
		 get { } //Length: 5
		 set { } //Length: 222
	}

	internal JValue(object value, JTokenType type) { }

	public JValue(object value) { }

	public JValue(Uri value) { }

	public JValue(Guid value) { }

	public JValue(string value) { }

	public JValue(bool value) { }

	public JValue(DateTimeOffset value) { }

	public JValue(TimeSpan value) { }

	public JValue(float value) { }

	public JValue(double value) { }

	[CLSCompliant(False)]
	public JValue(ulong value) { }

	public JValue(decimal value) { }

	public JValue(long value) { }

	[NullableContext(1)]
	internal JValue(JValue other, JsonCloneSettings settings) { }

	public JValue(DateTime value) { }

	[NullableContext(1)]
	internal override JToken CloneToken(JsonCloneSettings settings) { }

	internal static int Compare(JTokenType valueType, object objA, object objB) { }

	[NullableContext(1)]
	private static int CompareBigInteger(BigInteger i1, object i2) { }

	[NullableContext(1)]
	private static int CompareFloat(object objA, object objB) { }

	public int CompareTo(JValue obj) { }

	[NullableContext(1)]
	public static JValue CreateComment(string value) { }

	[NullableContext(1)]
	public static JValue CreateNull() { }

	[NullableContext(1)]
	public static JValue CreateUndefined() { }

	[NullableContext(1)]
	internal override bool DeepEquals(JToken node) { }

	public bool Equals(JValue other) { }

	public override bool Equals(object obj) { }

	public override bool get_HasValues() { }

	public override JTokenType get_Type() { }

	public object get_Value() { }

	internal override int GetDeepHashCode() { }

	public override int GetHashCode() { }

	[NullableContext(1)]
	protected override DynamicMetaObject GetMetaObject(Expression parameter) { }

	private static JTokenType GetStringValueType(Nullable<JTokenType> current) { }

	private static JTokenType GetValueType(Nullable<JTokenType> current, object value) { }

	private static bool Operation(ExpressionType operation, object objA, object objB, out object result) { }

	public void set_Value(object value) { }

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

	[NullableContext(1)]
	private object System.IConvertible.ToType(Type conversionType, IFormatProvider provider) { }

	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	public string ToString(string format, IFormatProvider formatProvider) { }

	[NullableContext(1)]
	public override string ToString() { }

	[NullableContext(1)]
	public string ToString(IFormatProvider formatProvider) { }

	[NullableContext(1)]
	private static bool ValuesEquals(JValue v1, JValue v2) { }

	[NullableContext(1)]
	public override void WriteTo(JsonWriter writer, JsonConverter[] converters) { }

}
