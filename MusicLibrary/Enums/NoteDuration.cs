using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicLibrary.Enums
{
    /// <summary>
    /// Тривалість ноти
    /// </summary>
    public enum NoteDuration
    {
        /// <summary>
        /// Ціла нота (whole note) - 4 долі
        /// </summary>
        Whole = 4,

        /// <summary>
        /// Половинна нота (half note) - 2 долі
        /// </summary>
        Half = 2,

        /// <summary>
        /// Четвертна нота (quarter note) - 1 доля
        /// </summary>
        Quarter = 1,

        /// <summary>
        /// Восьма нота (eighth note) - 0.5 долі
        /// </summary>
        Eighth = 0,

        /// <summary>
        /// Шістнадцята нота (sixteenth note) - 0.25 долі
        /// </summary>
        Sixteenth = -1
    }
}