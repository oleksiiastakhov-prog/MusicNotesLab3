using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MusicLibrary.Interfaces;
using MusicLibrary.Models;

namespace MusicLibrary.Singleton
{
    /// <summary>
    /// Singleton для управління музичною бібліотекою
    /// Забезпечує єдину точку доступу до прототипів нот
    /// </summary>
    public sealed class MusicLibraryManager
    {
        // Єдиний екземпляр (Singleton Pattern)
        private static readonly Lazy<MusicLibraryManager> instance =
            new Lazy<MusicLibraryManager>(() => new MusicLibraryManager());

        // Словник з прототипами нот
        private readonly Dictionary<string, INote> notePrototypes;

        /// <summary>
        /// Публічний доступ до екземпляру Singleton
        /// </summary>
        public static MusicLibraryManager Instance => instance.Value;

        /// <summary>
        /// Приватний конструктор (Singleton Pattern)
        /// Ініціалізує прототипи всіх 7 нот
        /// </summary>
        private MusicLibraryManager()
        {
            notePrototypes = new Dictionary<string, INote>
            {
                { "C", new NoteC() },
                { "D", new NoteD() },
                { "E", new NoteE() },
                { "F", new NoteF() },
                { "G", new NoteG() },
                { "A", new NoteA() },
                { "B", new NoteB() }
            };

            Console.WriteLine("✓ MusicLibraryManager ініціалізовано (Singleton)");
            Console.WriteLine($"✓ Завантажено {notePrototypes.Count} прототипів нот");
        }

        /// <summary>
        /// Отримати прототип ноти за англійською назвою
        /// </summary>
        public INote GetNotePrototype(string englishName)
        {
            if (notePrototypes.ContainsKey(englishName.ToUpper()))
            {
                return notePrototypes[englishName.ToUpper()];
            }
            throw new ArgumentException($"Нота з назвою '{englishName}' не знайдена");
        }

        /// <summary>
        /// Отримати всі доступні прототипи нот
        /// </summary>
        public IEnumerable<INote> GetAllPrototypes()
        {
            return notePrototypes.Values;
        }

        /// <summary>
        /// Перевірка існування ноти
        /// </summary>
        public bool HasNote(string englishName)
        {
            return notePrototypes.ContainsKey(englishName.ToUpper());
        }

        /// <summary>
        /// Отримати кількість доступних прототипів
        /// </summary>
        public int GetPrototypesCount()
        {
            return notePrototypes.Count;
        }

        /// <summary>
        /// Вивести інформацію про всі прототипи
        /// </summary>
        public void PrintAllPrototypes()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║           ДОСТУПНІ ПРОТОТИПИ НОТ (4-та октава)             ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════╝");

            foreach (var prototype in notePrototypes.Values)
            {
                Console.WriteLine($"• {prototype.Name,-6} ({prototype.EnglishName}) - {prototype.BaseFrequency,7:F2} Гц");
            }
            Console.WriteLine();
        }
    }
}