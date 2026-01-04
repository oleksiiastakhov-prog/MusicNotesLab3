using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MusicLibrary.Enums;
using MusicLibrary.Interfaces;

namespace MusicLibrary.Models
{
    /// <summary>
    /// Базовий абстрактний клас для музичної ноти (Prototype Pattern)
    /// </summary>
    public abstract class Note : INote
    {
        // Властивості
        public abstract string Name { get; }
        public abstract string EnglishName { get; }
        public abstract double BaseFrequency { get; }
        public int Octave { get; set; }
        public NoteDuration Duration { get; set; }

        // Конструктор за замовчуванням (4-та октава, четвертна нота)
        protected Note()
        {
            Octave = 4;
            Duration = NoteDuration.Quarter;
        }

        // Конструктор з параметрами
        protected Note(int octave, NoteDuration duration)
        {
            Octave = octave;
            Duration = duration;
        }

        // Копіюючий конструктор
        protected Note(Note other)
        {
            Octave = other.Octave;
            Duration = other.Duration;
        }

        /// <summary>
        /// Обчислює реальну частоту ноти з урахуванням октави
        /// Формула: f = f0 * 2^(октава - 4)
        /// </summary>
        public double GetFrequency()
        {
            // Зсув відносно 4-ї октави
            int octaveShift = Octave - 4;
            return BaseFrequency * Math.Pow(2, octaveShift);
        }

        /// <summary>
        /// Повертає тривалість у мілісекундах
        /// Припускаємо темп 120 BPM (ударів на хвилину)
        /// </summary>
        public int GetDurationInMs()
        {
            // При темпі 120 BPM: 1 четвертна нота = 500 мс
            const int quarterNoteMs = 500;

            switch (Duration)
            {
                case NoteDuration.Whole:
                    return quarterNoteMs * 4;  // 2000 мс
                case NoteDuration.Half:
                    return quarterNoteMs * 2;  // 1000 мс
                case NoteDuration.Quarter:
                    return quarterNoteMs;      // 500 мс
                case NoteDuration.Eighth:
                    return quarterNoteMs / 2;  // 250 мс
                case NoteDuration.Sixteenth:
                    return quarterNoteMs / 4;  // 125 мс
                default:
                    return quarterNoteMs;
            }
        }

        /// <summary>
        /// Клонування з базовими параметрами
        /// </summary>
        public object Clone()
        {
            return MemberwiseClone();
        }

        /// <summary>
        /// Клонування з модифікацією параметрів (Prototype Pattern)
        /// </summary>
        public abstract INote Clone(int octave, NoteDuration duration);

        /// <summary>
        /// Текстове представлення ноти
        /// </summary>
        public override string ToString()
        {
            string durationStr = GetDurationString();
            return $"{Name} ({EnglishName}) | Октава: {Octave} | Тривалість: {durationStr} | Частота: {GetFrequency():F2} Гц";
        }

        /// <summary>
        /// Повертає текстову назву тривалості
        /// </summary>
        private string GetDurationString()
        {
            switch (Duration)
            {
                case NoteDuration.Whole:
                    return "Ціла (whole)";
                case NoteDuration.Half:
                    return "Половинна (half)";
                case NoteDuration.Quarter:
                    return "Четвертна (quarter)";
                case NoteDuration.Eighth:
                    return "Восьма (eighth)";
                case NoteDuration.Sixteenth:
                    return "Шістнадцята (sixteenth)";
                default:
                    return "Невідома";
            }
        }

        /// <summary>
        /// Порівняння нот
        /// </summary>
        public override bool Equals(object obj)
        {
            if (obj == null || !(obj is Note))
                return false;

            Note other = (Note)obj;
            return EnglishName == other.EnglishName &&
                   Octave == other.Octave &&
                   Duration == other.Duration;
        }

        /// <summary>
        /// Хеш-код
        /// </summary>
        public override int GetHashCode()
        {
            return EnglishName.GetHashCode() ^ Octave.GetHashCode() ^ Duration.GetHashCode();
        }
    }
}
