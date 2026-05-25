using System;

namespace Lab_1._4_ASD
{
	public class SortAlgorithms
	{
		public void InsertionSort(Student[] students,int size) 
		{
			for (int i = 1; i < size; i++) 
			{
				Student element = students[i];
				int j = i - 1;

				while (j >= 0 && (students[j].Student_ID > element.Student_ID)) 
				{
					students[j + 1] = students[j];
					j--;
				}

				students[j + 1] = element;	
			}
		}

		public void InsertionSort2(Student[][] groups) 
		{
			for (int i = 0; i < groups.Length; i++) 
			{
                InsertionSort(groups[i], groups[i].Length);
            }

        }

        public void BucketSort(Student[] students)
        {
            if (students == null || students.Length <= 1)
                return;

            const int MIN_ID = 1000000;
            const int MAX_ID = 9999999;
            const int RANGE = MAX_ID - MIN_ID + 1;

            int n = students.Length;
            int bucketCount = n;
            int bucketSize = (RANGE + bucketCount - 1) / bucketCount; 

            List<Student>[] buckets = new List<Student>[bucketCount];
            for (int i = 0; i < bucketCount; i++)
                buckets[i] = new List<Student>();

            for (int i = 0; i < n; i++)
            {
                int id = students[i].Student_ID;
                int bucketIndex = (id - MIN_ID) / bucketSize;
                if (bucketIndex >= bucketCount) bucketIndex = bucketCount - 1;
                buckets[bucketIndex].Add(students[i]);
            }

            int index = 0;
            for (int i = 0; i < bucketCount; i++)
            {
                List<Student> bucket = buckets[i];
                InsertionSortList(bucket); 
                for (int j = 0; j < bucket.Count; j++)
                    students[index++] = bucket[j];
            }
        }

        private void InsertionSortList(List<Student> list)
        {
            for (int i = 1; i < list.Count; i++)
            {
                Student key = list[i];
                int j = i - 1;
                while (j >= 0 && list[j].Student_ID > key.Student_ID)
                {
                    list[j + 1] = list[j];
                    j--;
                }
                list[j + 1] = key;
            }
        }
    }
}
