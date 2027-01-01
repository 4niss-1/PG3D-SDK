namespace System.Linq.Expressions.Interpreter;

internal abstract class InitializeLocalInstruction : LocalAccessInstruction
{
	internal sealed class ImmutableBox : InitializeLocalInstruction
	{
		private readonly object _defaultValue; //Field offset: 0x18

		public override string InstructionName
		{
			 get { } //Length: 44
		}

		internal ImmutableBox(int index, object defaultValue) { }

		public override string get_InstructionName() { }

		public override int Run(InterpretedFrame frame) { }

	}

	internal sealed class ImmutableRefBox : InitializeLocalInstruction
	{

		public override string InstructionName
		{
			 get { } //Length: 44
		}

		internal ImmutableRefBox(int index) { }

		public override string get_InstructionName() { }

		public override int Run(InterpretedFrame frame) { }

	}

	internal sealed class ImmutableValue : InitializeLocalInstruction, IBoxableInstruction
	{
		private readonly object _defaultValue; //Field offset: 0x18

		public override string InstructionName
		{
			 get { } //Length: 44
		}

		internal ImmutableValue(int index, object defaultValue) { }

		public Instruction BoxIfIndexMatches(int index) { }

		public override string get_InstructionName() { }

		public override int Run(InterpretedFrame frame) { }

	}

	internal sealed class MutableBox : InitializeLocalInstruction
	{
		private readonly Type _type; //Field offset: 0x18

		public override string InstructionName
		{
			 get { } //Length: 44
		}

		internal MutableBox(int index, Type type) { }

		public override string get_InstructionName() { }

		public override int Run(InterpretedFrame frame) { }

	}

	internal sealed class MutableValue : InitializeLocalInstruction, IBoxableInstruction
	{
		private readonly Type _type; //Field offset: 0x18

		public override string InstructionName
		{
			 get { } //Length: 44
		}

		internal MutableValue(int index, Type type) { }

		public Instruction BoxIfIndexMatches(int index) { }

		public override string get_InstructionName() { }

		public override int Run(InterpretedFrame frame) { }

	}

	internal sealed class Parameter : InitializeLocalInstruction, IBoxableInstruction
	{

		public override string InstructionName
		{
			 get { } //Length: 44
		}

		internal Parameter(int index) { }

		public Instruction BoxIfIndexMatches(int index) { }

		public override string get_InstructionName() { }

		public override int Run(InterpretedFrame frame) { }

	}

	internal sealed class ParameterBox : InitializeLocalInstruction
	{

		public override string InstructionName
		{
			 get { } //Length: 44
		}

		public ParameterBox(int index) { }

		public override string get_InstructionName() { }

		public override int Run(InterpretedFrame frame) { }

	}

	internal sealed class Reference : InitializeLocalInstruction, IBoxableInstruction
	{

		public override string InstructionName
		{
			 get { } //Length: 44
		}

		internal Reference(int index) { }

		public Instruction BoxIfIndexMatches(int index) { }

		public override string get_InstructionName() { }

		public override int Run(InterpretedFrame frame) { }

	}


	internal InitializeLocalInstruction(int index) { }

}
