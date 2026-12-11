using System;

namespace ResourceOrderingSystem
{
    // Класс для представления элементов ComboBox
    public class ComboBoxItem
    {
        #region Свойства

        // Отображаемый текст элемента
        public string Text { get; }

        // Значение элемента (может быть любого типа)
        public object Value { get; }

        #endregion

        #region Конструктор

        // Конструктор: создание элемента с текстом и значением
        public ComboBoxItem(string text, object value)
        {
            Text = text;
            Value = value;
        }

        #endregion

        #region Переопределенные методы

        // Преобразование в строку - возвращает отображаемый текст
        public override string ToString() => Text;

        // Сравнение двух элементов ComboBoxItem
        public override bool Equals(object obj)
        {
            if (obj is ComboBoxItem other)
            {
                // Сравнение по значению
                return Value?.Equals(other.Value) ?? other.Value == null;
            }
            return false;
        }

        // Получение хэш-кода на основе значения
        public override int GetHashCode()
        {
            return Value?.GetHashCode() ?? 0;
        }

        #endregion
    }
}