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
    /// Нота До (C) - Прототип
    /// Базова частота: 261.63 Гц (4-та октава)
    /// </summary>
    public class NoteC : Note
    {
        public override string Name => "До";
        public override string EnglishName => "C";
        public override double BaseFrequency => 261.63;

        // Конструктор за замовчуванням
        public NoteC() : base() { }

        // Конструктор з параметрами
        public NoteC(int octave, NoteDuration duration) : base(octave, duration) { }

        // Копіюючий конструктор
        private NoteC(NoteC other) : base(other) { }

        /// <summary>
        /// Клонування з новими параметрами (Prototype Pattern)
        /// </summary>
        public override INote Clone(int octave, NoteDuration duration)
        {
            return new NoteC(octave, duration);
        }
    }
}