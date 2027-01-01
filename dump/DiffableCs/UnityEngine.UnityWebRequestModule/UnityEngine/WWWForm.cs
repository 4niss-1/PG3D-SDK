namespace UnityEngine;

public class WWWForm
{
	private static byte[] dDash; //Field offset: 0x0
	private static byte[] crlf; //Field offset: 0x8
	private static byte[] contentTypeHeader; //Field offset: 0x10
	private static byte[] dispositionHeader; //Field offset: 0x18
	private static byte[] endQuote; //Field offset: 0x20
	private static byte[] fileNameField; //Field offset: 0x28
	private static byte[] ampersand; //Field offset: 0x30
	private static byte[] equal; //Field offset: 0x38
	private List<byte[]> formData; //Field offset: 0x10
	private List<string> fieldNames; //Field offset: 0x18
	private List<string> fileNames; //Field offset: 0x20
	private List<string> types; //Field offset: 0x28
	private byte[] boundary; //Field offset: 0x30
	private bool containsFiles; //Field offset: 0x38

	public byte[] data
	{
		 get { } //Length: 4022
	}

	internal static Encoding DefaultEncoding
	{
		 get { } //Length: 9
	}

	public Dictionary<string, string> headers
	{
		 get { } //Length: 301
	}

	private static WWWForm() { }

	public WWWForm() { }

	public void AddBinaryData(string fieldName, byte[] contents, string fileName, string mimeType) { }

	public void AddField(string fieldName, string value) { }

	public void AddField(string fieldName, string value, Encoding e) { }

	public void AddField(string fieldName, int i) { }

	public byte[] get_data() { }

	internal static Encoding get_DefaultEncoding() { }

	public Dictionary<string, string> get_headers() { }

}
