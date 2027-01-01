namespace BestHTTP.JSON;

public class Json
{
	private const int TOKEN_NONE; //Field offset: 0x0
	private const int TOKEN_CURLY_OPEN; //Field offset: 0x0
	private const int TOKEN_CURLY_CLOSE; //Field offset: 0x0
	private const int TOKEN_SQUARED_OPEN; //Field offset: 0x0
	private const int TOKEN_SQUARED_CLOSE; //Field offset: 0x0
	private const int TOKEN_COLON; //Field offset: 0x0
	private const int TOKEN_COMMA; //Field offset: 0x0
	private const int TOKEN_STRING; //Field offset: 0x0
	private const int TOKEN_NUMBER; //Field offset: 0x0
	private const int TOKEN_TRUE; //Field offset: 0x0
	private const int TOKEN_FALSE; //Field offset: 0x0
	private const int TOKEN_NULL; //Field offset: 0x0
	private const int BUILDER_CAPACITY; //Field offset: 0x0

	public Json() { }

	public static object Decode(string json) { }

	public static object Decode(string json, ref bool success) { }

	protected static void EatWhitespace(char[] json, ref int index) { }

	public static string Encode(object json) { }

	protected static int GetLastIndexOfNumber(char[] json, int index) { }

	protected static int LookAhead(char[] json, int index) { }

	protected static int NextToken(char[] json, ref int index) { }

	protected static List<object> ParseArray(char[] json, ref int index, ref bool success) { }

	protected static double ParseNumber(char[] json, ref int index, ref bool success) { }

	protected static Dictionary<string, object> ParseObject(char[] json, ref int index, ref bool success) { }

	protected static string ParseString(char[] json, ref int index, ref bool success) { }

	protected static object ParseValue(char[] json, ref int index, ref bool success) { }

	protected static bool SerializeArray(IList anArray, StringBuilder builder) { }

	protected static bool SerializeNumber(double number, StringBuilder builder) { }

	protected static bool SerializeObject(IDictionary anObject, StringBuilder builder) { }

	protected static bool SerializeString(string aString, StringBuilder builder) { }

	protected static bool SerializeValue(object value, StringBuilder builder) { }

}
