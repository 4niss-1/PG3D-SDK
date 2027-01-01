namespace Unity.Collections;

[Extension]
[GenerateTestsForBurstCompatibility]
public static class NativeSortExtension
{
	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	public struct DefaultComparer`1 : IComparer<T>
	{

		public int Compare(T x, T y) { }

	}


	private static void Heapify(void* array, int i, int n, int lo, U comp) { }

	private static void HeapSort(void* array, int lo, int hi, U comp) { }

	private static void InsertionSort(void* array, int lo, int hi, U comp) { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int), typeof(Unity.Collections.NativeSortExtension+DefaultComparer`1<System.Int32>)})]
	internal static void IntroSort(void* array, int length, U comp) { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int), typeof(Unity.Collections.NativeSortExtension+DefaultComparer`1<System.Int32>)})]
	internal static void IntroSort_R(void* array, int lo, int hi, int depth, U comp) { }

	private static int Partition(void* array, int lo, int hi, U comp) { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int), typeof(Unity.Collections.NativeSortExtension+DefaultComparer`1<System.Int32>)})]
	public static void Sort(T* array, int length, U comp) { }

	private static void Swap(void* array, int lhs, int rhs) { }

	private static void SwapIfGreaterWithItems(void* array, int lhs, int rhs, U comp) { }

}
