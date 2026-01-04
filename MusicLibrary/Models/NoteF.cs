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
    /// Нота Фа (F) - Прототип
    /// Базова частота: 349.23 Гц (4-та октава)
    /// </summary>
    public class NoteF : Note
    {
        public override string Name => "Фа";
        public override string EnglishName => "F";
        public override double BaseFrequency => 349.23;

        // Конструктор за замовчуванням
        public NoteF() : base() { }

        // Конструктор з параметрами
        public NoteF(int octave, NoteDuration duration) : base(octave, duration) { }

        // Копіюючий конструктор
        private NoteF(NoteF other) : base(other) { }

        /// <summary>
        /// Клонування з новими параметрами (Prototype Pattern)
        /// </summary>
        public override INote Clone(int octave, NoteDuration duration)
        {
            return new NoteF(octave, duration);
        }
    }
}