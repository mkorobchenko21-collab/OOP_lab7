using DoublyLinkedListLib;

namespace DoublyLinkedListApp
{
    class Program
    {
        /// <summary>
        /// Допоміжний метод для виведення списку на консоль.
        /// </summary>
        /// <param name="list">Список для виведення.</param>
        static void PrintList(IDoublyLinkedList list)
        {
            foreach (var item in list)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();
        }

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            DoublyLinkedList list = new DoublyLinkedList();

            list.AddLast(5);
            list.AddLast(12);
            list.AddLast(7);
            list.AddLast(20);
            list.AddLast(3);
            list.AddLast(15);

            Console.WriteLine("Початковий список (використання foreach):");
            PrintList(list);

            int indexToRead = 2;
            Console.WriteLine($"\nЕлемент за індексом {indexToRead}: {list[indexToRead]}");

            int targetValue = 7;
            int foundIndex = list.FindFirst(targetValue);

            if (foundIndex == -1)
                Console.WriteLine($"\nЧисло {targetValue} не знайдено у списку.");
            else
                Console.WriteLine($"\nПерше входження числа {targetValue} знаходиться за індексом {foundIndex}.");

            int oddPositionsSum = list.SumOfOddPositions();
            Console.WriteLine($"\nСума елементів на непарних позиціях: {oddPositionsSum}");

            int threshold = 10;
            IDoublyLinkedList filteredList = list.GetElementsGreaterThan(threshold);
            Console.WriteLine($"\nНовий список з елементами, більшими за {threshold}:");
            PrintList(filteredList);

            int indexToRemove = 4; // Видаляємо '3'
            list.RemoveAt(indexToRemove);
            Console.WriteLine($"\nСписок після видалення елемента за індексом {indexToRemove}:");
            PrintList(list);

            Console.WriteLine("\nВидалення елементів, більших за середнє значення...");
            list.RemoveGreaterThanAverage();
            Console.WriteLine("Список після видалення:");
            PrintList(list);
        }
    }
}
