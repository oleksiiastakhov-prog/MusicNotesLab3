using System;
using System.Collections.Generic;
using MusicLibrary.Enums;
using MusicLibrary.Interfaces;
using MusicLibrary.Models;
using MusicLibrary.Singleton;

namespace MusicConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║    ДЕМОНСТРАЦІЯ ПАТЕРНУ PROTOTYPE - МУЗИЧНІ НОТИ           ║");
            Console.WriteLine("║    Студент: Астахов Олексій, Група: ІТШІ-24-1              ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
            Console.WriteLine();

            // Отримуємо Singleton екземпляр менеджера (демонстрація Singleton Pattern)
            Console.WriteLine("═══ 1. Ініціалізація Singleton Manager ═══");
            var manager = MusicLibraryManager.Instance;
            Console.WriteLine();

            // Виводимо всі доступні прототипи
            manager.PrintAllPrototypes();

            // Демонстрація створення базових прототипів
            DemonstrateBasicPrototypes();

            // Демонстрація клонування з різними параметрами
            DemonstrateCloningWithParameters();

            // Демонстрація використання різних октав
            DemonstrateOctaveChanges();

            // Демонстрація різної тривалості
            DemonstrateDurationChanges();

            // Демонстрація створення простої мелодії
            DemonstrateSimpleMelody();

            // Демонстрація використання Singleton для отримання прототипів
            DemonstrateSingletonUsage();

            Console.WriteLine("\n╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║              ДЕМОНСТРАЦІЮ ЗАВЕРШЕНО                        ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
            Console.WriteLine("\nНатисніть будь-яку клавішу для завершення...");
            Console.ReadKey();
        }

        /// <summary>
        /// Демонстрація створення базових прототипів
        /// </summary>
        static void DemonstrateBasicPrototypes()
        {
            Console.WriteLine("═══ 2. Створення базових прототипів нот ═══");

            INote noteC = new NoteC();
            INote noteD = new NoteD();
            INote noteE = new NoteE();

            Console.WriteLine($"Прототип: {noteC}");
            Console.WriteLine($"Прототип: {noteD}");
            Console.WriteLine($"Прототип: {noteE}");
            Console.WriteLine();
        }

        /// <summary>
        /// Демонстрація клонування нот з різними параметрами (Prototype Pattern)
        /// </summary>
        static void DemonstrateCloningWithParameters()
        {
            Console.WriteLine("═══ 3. Клонування прототипів з новими параметрами (Prototype Pattern) ═══");

            // Створюємо базовий прототип
            INote prototypeC = new NoteC();
            Console.WriteLine($"Оригінальний прототип: {prototypeC}");
            Console.WriteLine();

            // Клонуємо з різними параметрами
            INote clone1 = prototypeC.Clone(5, NoteDuration.Whole);
            INote clone2 = prototypeC.Clone(3, NoteDuration.Eighth);
            INote clone3 = prototypeC.Clone(6, NoteDuration.Half);

            Console.WriteLine("Клони з різними параметрами:");
            Console.WriteLine($"Клон 1: {clone1}");
            Console.WriteLine($"Клон 2: {clone2}");
            Console.WriteLine($"Клон 3: {clone3}");
            Console.WriteLine();
        }

        /// <summary>
        /// Демонстрація впливу октави на частоту
        /// </summary>
        static void DemonstrateOctaveChanges()
        {
            Console.WriteLine("═══ 4. Демонстрація впливу октави на частоту ═══");

            INote baseNote = new NoteA(); // Ля 4-ї октави (440 Гц - камертон)
            Console.WriteLine($"Базова нота (камертон): {baseNote}");
            Console.WriteLine();

            Console.WriteLine("Та сама нота в різних октавах:");
            for (int octave = 2; octave <= 6; octave++)
            {
                INote note = baseNote.Clone(octave, NoteDuration.Quarter);
                Console.WriteLine($"  Октава {octave}: {note.GetFrequency():F2} Гц");
            }
            Console.WriteLine();
        }

        /// <summary>
        /// Демонстрація різної тривалості нот
        /// </summary>
        static void DemonstrateDurationChanges()
        {
            Console.WriteLine("═══ 5. Демонстрація різної тривалості нот ═══");

            INote baseNote = new NoteC();

            var durations = new[]
            {
                NoteDuration.Whole,
                NoteDuration.Half,
                NoteDuration.Quarter,
                NoteDuration.Eighth,
                NoteDuration.Sixteenth
            };

            Console.WriteLine("Нота До з різною тривалістю:");
            foreach (var duration in durations)
            {
                INote note = baseNote.Clone(4, duration);
                Console.WriteLine($"  {note}");
                Console.WriteLine($"    Тривалість у мс: {note.GetDurationInMs()} мс");
            }
            Console.WriteLine();
        }

        /// <summary>
        /// Демонстрація створення простої мелодії
        /// </summary>
        static void DemonstrateSimpleMelody()
        {
            Console.WriteLine("═══ 6. Створення простої мелодії (гама До мажор) ═══");

            // Створюємо гаму До мажор: До-Ре-Мі-Фа-Соль-Ля-Сі-До
            var melody = new List<INote>
            {
                new NoteC(4, NoteDuration.Quarter),
                new NoteD(4, NoteDuration.Quarter),
                new NoteE(4, NoteDuration.Quarter),
                new NoteF(4, NoteDuration.Quarter),
                new NoteG(4, NoteDuration.Quarter),
                new NoteA(4, NoteDuration.Quarter),
                new NoteB(4, NoteDuration.Quarter),
                new NoteC(5, NoteDuration.Half)  // Октавою вище
            };

            Console.WriteLine("Гама До мажор (4-та октава):");
            int noteNumber = 1;
            foreach (var note in melody)
            {
                Console.WriteLine($"  {noteNumber}. {note.Name,-6} - {note.GetFrequency(),7:F2} Гц");
                noteNumber++;
            }
            Console.WriteLine();

            // Розрахунок загальної тривалості
            int totalDuration = 0;
            foreach (var note in melody)
            {
                totalDuration += note.GetDurationInMs();
            }
            Console.WriteLine($"Загальна тривалість мелодії: {totalDuration} мс ({totalDuration / 1000.0:F1} секунд)");
            Console.WriteLine();
        }

        /// <summary>
        /// Демонстрація використання Singleton для отримання прототипів
        /// </summary>
        static void DemonstrateSingletonUsage()
        {
            Console.WriteLine("═══ 7. Використання Singleton Manager для отримання прототипів ═══");

            var manager = MusicLibraryManager.Instance;

            // Отримуємо прототипи через Singleton
            Console.WriteLine("Отримання прототипів через Singleton Manager:");

            INote protoC = manager.GetNotePrototype("C");
            INote protoG = manager.GetNotePrototype("G");
            INote protoB = manager.GetNotePrototype("B");

            Console.WriteLine($"  Отримано прототип: {protoC.Name} ({protoC.EnglishName})");
            Console.WriteLine($"  Отримано прототип: {protoG.Name} ({protoG.EnglishName})");
            Console.WriteLine($"  Отримано прототип: {protoB.Name} ({protoB.EnglishName})");
            Console.WriteLine();

            // Клонуємо отримані прототипи
            Console.WriteLine("Клонування отриманих прототипів:");
            INote cloneC = protoC.Clone(6, NoteDuration.Whole);
            INote cloneG = protoG.Clone(3, NoteDuration.Eighth);

            Console.WriteLine($"  {cloneC}");
            Console.WriteLine($"  {cloneG}");
            Console.WriteLine();

            // Перевіряємо, що Singleton завжди повертає той самий екземпляр
            var manager2 = MusicLibraryManager.Instance;
            Console.WriteLine($"Перевірка Singleton: manager1 == manager2 ? {manager == manager2}");
            Console.WriteLine();
        }
    }
}