using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MusicLibrary.Enums;

namespace MusicLibrary.Interfaces
{
    /// <summary>
    /// Інтерфейс для всіх музичних нот (Prototype Pattern)
    /// Забезпечує можливість клонування з модифікацією параметрів
    /// </summary>
    public interface INote : ICloneable
    {
        /// <summary>
        /// Назва ноти (До, Ре, Мі, Фа, Соль, Ля, Сі)
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Англійська назва ноти (C, D, E, F, G, A, B)
        /// </summary>
        string EnglishName { get; }

        /// <summary>
        /// Базова частота ноти в Гц (для 4-ї октави)
        /// </summary>
        double BaseFrequency { get; }

        /// <summary>
        /// Октава (0-8)
        /// </summary>
        int Octave { get; set; }

        /// <summary>
        /// Тривалість ноти
        /// </summary>
        NoteDuration Duration { get; set; }

        /// <summary>
        /// Реальна частота ноти з урахуванням октави
        /// </summary>
        double GetFrequency();

        /// <summary>
        /// Тривалість у мілісекундах (для програвання)
        /// </summary>
        int GetDurationInMs();

        /// <summary>
        /// Клонування ноти з можливістю зміни параметрів
        /// </summary>
        INote Clone(int octave, NoteDuration duration);

        /// <summary>
        /// Текстове представлення ноти
        /// </summary>
        string ToString();
    }
}