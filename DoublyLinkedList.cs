using System.Collections;

namespace DoublyLinkedListLib
{
    /// <summary>
    /// Реалізація двоспрямованого списку цілих чисел.
    /// </summary>
    public class DoublyLinkedList : IDoublyLinkedList
    {
        private Node head;
        private Node tail;
        private int count;

        /// <summary>
        /// Повертає кількість елементів у списку.
        /// </summary>
        public int Count => count;

        /// <summary>
        /// Додає елемент в кінець списку.
        /// </summary>
        public void AddLast(int data)
        {
            Node newNode = new Node(data);

            if (head == null)
            {
                head = newNode;
                tail = newNode;
            }
            else
            {
                tail.Next = newNode;
                newNode.Previous = tail;
                tail = newNode;
            }
            count++;
        }

        /// <summary>
        /// Індексатор для отримання значення.
        /// </summary>
        public int this[int index]
        {
            get
            {
                ValidateIndex(index);
                Node current = GetNodeAt(index);
                return current.Data;
            }
        }

        /// <summary>
        /// Видаляє елемент за індексом.
        /// </summary>
        public void RemoveAt(int index)
        {
            ValidateIndex(index);
            Node target = GetNodeAt(index);
            RemoveNode(target);
        }

        /// <summary>
        /// Знаходить перше входження елемента та повертає його індекс (або -1).
        /// </summary>
        public int FindFirst(int value)
        {
            int currentIndex = 0;
            Node current = head;

            while (current != null)
            {
                if (current.Data == value)
                {
                    return currentIndex;
                }
                current = current.Next;
                currentIndex++;
            }

            return -1;
        }

        /// <summary>
        /// Обчислює суму елементів на непарних позиціях (1, 3, 5...).
        /// </summary>
        public int SumOfOddPositions()
        {
            int sum = 0;
            int position = 1;
            Node current = head;

            while (current != null)
            {
                if (position % 2 != 0)
                {
                    sum += current.Data;
                }

                position++;
                current = current.Next;
            }

            return sum;
        }

        /// <summary>
        /// Повертає новий список з елементами, більшими за вказане значення.
        /// </summary>
        public IDoublyLinkedList GetElementsGreaterThan(int minval)
        {
            DoublyLinkedList newList = new DoublyLinkedList();
            Node current = head;

            while (current != null)
            {
                if (current.Data > minval)
                {
                    newList.AddLast(current.Data);
                }
                current = current.Next;
            }

            return newList;
        }

        /// <summary>
        /// Допоміжний метод для обчислення середнього значення.
        /// </summary>
        private double CalculateAverage()
        {
            if (count == 0) return 0;
            double sum = 0;
            Node current = head;
            while (current != null)
            {
                sum += current.Data;
                current = current.Next;
            }
            return sum / count;
        }

        /// <summary>
        /// Видаляє елементи, більші за середнє значення списку.
        /// </summary>
        public void RemoveGreaterThanAverage()
        {
            if (count == 0) return;

            double average = CalculateAverage();
            Node current = head;

            while (current != null)
            {
                Node nextNode = current.Next;
                if (current.Data > average)
                {
                    RemoveNode(current);
                }
                current = nextNode;
            }
        }

        /// <summary>
        /// Реалізація ітератора для підтримки foreach.
        /// </summary>
        public IEnumerator<int> GetEnumerator()
        {
            Node current = head;
            while (current != null)
            {
                yield return current.Data;
                current = current.Next;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        /// <summary>
        /// Допоміжний метод для перевірки валідності індексу.
        /// </summary>
        private void ValidateIndex(int index)
        {
            if (index < 0 || index >= count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Індекс поза межами списку.");
            }
        }

        /// <summary>
        /// Допоміжний метод для отримання вузла за індексом.
        /// </summary>
        private Node GetNodeAt(int index)
        {
            Node current = head;
            for (int i = 0; i < index; i++)
            {
                current = current.Next;
            }
            return current;
        }

        /// <summary>
        /// Допоміжний метод для видалення конкретного вузла зі списку.
        /// </summary>
        private void RemoveNode(Node node)
        {
            if (node.Previous != null)
            {
                node.Previous.Next = node.Next;
            }
            else
            {
                head = node.Next;
            }

            if (node.Next != null)
            {
                node.Next.Previous = node.Previous;
            }
            else
            {
                tail = node.Previous;
            }

            count--;
        }
    }
}
