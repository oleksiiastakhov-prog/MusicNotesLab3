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
    /// Нота Ре (D) - Прототип
    /// Базова частота: 293.66 Гц (4-та октава)
    /// </summary>
    public class NoteD : Note
    {
        public override string Name => "Ре";
        public override string EnglishName => "D";
        public override double BaseFrequency => 293.66;

        // Конструктор за замовчуванням
        public NoteD() : base() { }

        // Конструктор з параметрами
        public NoteD(int octave, NoteDuration duration) : base(octave, duration) { }

        // Копіюючий конструктор
        private NoteD(NoteD other) : base(other) { }

        /// <summary>
        /// Клонування з новими параметрами (Prototype Pattern)
        /// </summary>
        public override INote Clone(int octave, NoteDuration duration)
        {
            return new NoteD(octave, duration);
        }
    }
}