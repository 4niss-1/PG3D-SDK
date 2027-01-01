namespace System.Runtime.CompilerServices;

public static class FormattableStringFactory
{
	private sealed class ConcreteFormattableString : FormattableString
	{
		private readonly string _format; //Field offset: 0x10
		private readonly object[] _arguments; //Field offset: 0x18

		public override int ArgumentCount
		{
			 get { } //Length: 26
		}

		public override string Format
		{
			 get { } //Length: 5
		}

		internal ConcreteFormattableString(string format, object[] arguments) { }

		public override int get_ArgumentCount() { }

		public override string get_Format() { }

		public override object GetArgument(int index) { }

		public override object[] GetArguments() { }

		public override string ToString(IFormatProvider formatProvider) { }

	}


	public static FormattableString Create(string format, object[] arguments) { }

}
