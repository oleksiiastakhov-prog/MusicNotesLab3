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
    /// Нота Ля (A) - Прототип
    /// Базова частота: 440.00 Гц (4-та октава) - стандарт камертону
    /// </summary>
    public class NoteA : Note
    {
        public override string Name => "Ля";
        public override string EnglishName => "A";
        public override double BaseFrequency => 440.00;

        // Конструктор за замовчуванням
        public NoteA() : base() { }

        // Конструктор з параметрами
        public NoteA(int octave, NoteDuration duration) : base(octave, duration) { }

        // Копіюючий конструктор
        private NoteA(NoteA other) : base(other) { }

        /// <summary>
        /// Клонування з новими параметрами (Prototype Pattern)
        /// </summary>
        public override INote Clone(int octave, NoteDuration duration)
        {
            return new NoteA(octave, duration);
        }
    }
}