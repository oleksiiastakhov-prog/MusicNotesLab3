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
    /// Нота Сі (B) - Прототип
    /// Базова частота: 493.88 Гц (4-та октава)
    /// </summary>
    public class NoteB : Note
    {
        public override string Name => "Сі";
        public override string EnglishName => "B";
        public override double BaseFrequency => 493.88;

        // Конструктор за замовчуванням
        public NoteB() : base() { }

        // Конструктор з параметрами
        public NoteB(int octave, NoteDuration duration) : base(octave, duration) { }

        // Копіюючий конструктор
        private NoteB(NoteB other) : base(other) { }

        /// <summary>
        /// Клонування з новими параметрами (Prototype Pattern)
        /// </summary>
        public override INote Clone(int octave, NoteDuration duration)
        {
            return new NoteB(octave, duration);
        }
    }
}