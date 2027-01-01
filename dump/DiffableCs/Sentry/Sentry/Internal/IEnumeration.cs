namespace Sentry.Internal;

[NullableContext(1)]
internal interface IEnumeration : IComparable
{

	internal string Value
	{
		 get { } //Length: 0
	}

	internal string get_Value() { }

}
