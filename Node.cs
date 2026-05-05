namespace DoublyLinkedListLib
{
    /// <summary>
    /// Вузол двоспрямованого списку.
    /// </summary>
    public class Node
    {
        /// <summary>
        /// Значення елемента.
        /// </summary>
        public int Data { get; set; }

        /// <summary>
        /// Посилання на наступний вузол.
        /// </summary>
        public Node Next { get; set; }

        /// <summary>
        /// Посилання на попередній вузол.
        /// </summary>
        public Node Previous { get; set; }

        /// <summary>
        /// Ініціалізує новий екземпляр класу Node із заданим значенням.
        /// </summary>
        /// <param name="data">Значення для збереження у вузлі.</param>
        public Node(int data)
        {
            Data = data;
            Next = null;
            Previous = null;
        }
    }
}
