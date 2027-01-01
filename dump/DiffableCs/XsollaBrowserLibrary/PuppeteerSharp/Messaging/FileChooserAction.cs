namespace PuppeteerSharp.Messaging;

[JsonConverter(typeof(StringEnumConverter))]
internal enum FileChooserAction
{
	Accept = 0,
	Fallback = 1,
	Cancel = 2,
}
