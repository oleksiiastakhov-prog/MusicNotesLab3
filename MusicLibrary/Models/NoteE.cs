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
    /// Нота Мі (E) - Прототип
    /// Базова частота: 329.63 Гц (4-та октава)
    /// </summary>
    public class NoteE : Note
    {
        public override string Name => "Мі";
        public override string EnglishName => "E";
        public override double BaseFrequency => 329.63;

        // Конструктор за замовчуванням
        public NoteE() : base() { }

        // Конструктор з параметрами
        public NoteE(int octave, NoteDuration duration) : base(octave, duration) { }

        // Копіюючий конструктор
        private NoteE(NoteE other) : base(other) { }

        /// <summary>
        /// Клонування з новими параметрами (Prototype Pattern)
        /// </summary>
        public override INote Clone(int octave, NoteDuration duration)
        {
            return new NoteE(octave, duration);
        }
    }
}