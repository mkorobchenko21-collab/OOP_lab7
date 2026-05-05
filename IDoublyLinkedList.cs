using System.Collections.Generic;

namespace DoublyLinkedListLib
{
    /// <summary>
    /// Інтерфейс для користувацького двоспрямованого списку.
    /// </summary>
    public interface IDoublyLinkedList : IEnumerable<int>
    {
        /// <summary>
        /// Додає новий елемент в кінець списку.
        /// </summary>
        /// <param name="data">Значення для додавання.</param>
        void AddLast(int data);

        /// <summary>
        /// Індексатор для отримання значення за індексом (тільки для читання).
        /// </summary>
        /// <param name="index">Індекс елемента.</param>
        /// <returns>Значення елемента за заданим індексом.</returns>
        int this[int index] { get; }

        /// <summary>
        /// Видаляє елемент за вказаним індексом.
        /// </summary>
        /// <param name="index">Індекс елемента для видалення.</param>
        void RemoveAt(int index);

        /// <summary>
        /// Знаходить індекс першого входження заданого елемента.
        /// </summary>
        /// <param name="value">Шукане значення.</param>
        /// <returns>Індекс елемента або -1, якщо не знайдено.</returns>
        int FindFirst(int value);

        /// <summary>
        /// Знаходить суму елементів, розташованих на непарних позиціях (нумерація з голови, починаючи з 1).
        /// </summary>
        /// <returns>Сума елементів.</returns>
        int SumOfOddPositions();

        /// <summary>
        /// Отримує новий список зі значень, які більші за задане.
        /// </summary>
        /// <param name="threshold">Порогове значення.</param>
        /// <returns>Новий об'єкт списку.</returns>
        IDoublyLinkedList GetElementsGreaterThan(int threshold);

        /// <summary>
        /// Видаляє всі елементи, значення яких більші за середнє арифметичне списку.
        /// </summary>
        void RemoveGreaterThanAverage();

        /// <summary>
        /// Кількість елементів у списку.
        /// </summary>
        int Count { get; }
    }
}
