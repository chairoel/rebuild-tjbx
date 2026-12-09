namespace TJBX
{
	public static class Extensions
	{
		public static void Fill<T>(this T[] arr, T with)
		{
			for (int i = 0; i < arr.Length; i++)
			{
				arr[i] = with;
			}
		}

		public static T[] SubArray<T>(this T[] data, int index, int length)
		{
			T[] array = new T[length];
			for (int i = 0; i < length && index + i < data.Length; i++)
			{
				array[i] = data[index + i];
			}
			return array;
		}
	}
}
