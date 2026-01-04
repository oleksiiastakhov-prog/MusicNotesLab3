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
    /// Нота Соль (G) - Прототип
    /// Базова частота: 392.00 Гц (4-та октава)
    /// </summary>
    public class NoteG : Note
    {
        public override string Name => "Соль";
        public override string EnglishName => "G";
        public override double BaseFrequency => 392.00;

        // Конструктор за замовчуванням
        public NoteG() : base() { }

        // Конструктор з параметрами
        public NoteG(int octave, NoteDuration duration) : base(octave, duration) { }

        // Копіюючий конструктор
        private NoteG(NoteG other) : base(other) { }

        /// <summary>
        /// Клонування з новими параметрами (Prototype Pattern)
        /// </summary>
        public override INote Clone(int octave, NoteDuration duration)
        {
            return new NoteG(octave, duration);
        }
    }
}