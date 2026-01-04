using Microsoft.VisualStudio.TestTools.UnitTesting;
using MusicLibrary.Models;
using MusicLibrary.Enums;
using MusicLibrary.Interfaces;
using MusicLibrary.Singleton;
using System;

namespace MusicLibrary.Tests
{
    [TestClass]
    public class NoteTests
    {
        [TestMethod]
        public void NoteC_DefaultConstructor_ReturnsCorrectValues()
        {
            // Arrange & Act
            var noteC = new NoteC();

            // Assert
            Assert.AreEqual("До", noteC.Name);
            Assert.AreEqual("C", noteC.EnglishName);
            Assert.AreEqual(261.63, noteC.BaseFrequency, 0.01);
            Assert.AreEqual(4, noteC.Octave);
            Assert.AreEqual(NoteDuration.Quarter, noteC.Duration);
        }

        [TestMethod]
        public void NoteC_ParameterizedConstructor_ReturnsCorrectValues()
        {
            // Arrange & Act
            var noteC = new NoteC(5, NoteDuration.Half);

            // Assert
            Assert.AreEqual(5, noteC.Octave);
            Assert.AreEqual(NoteDuration.Half, noteC.Duration);
        }

        [TestMethod]
        public void NoteC_GetFrequency_ReturnsCorrectFrequencyForOctave5()
        {
            // Arrange
            var noteC = new NoteC(5, NoteDuration.Quarter);
            double expected = 261.63 * 2; // 5-та октава = 4-та * 2

            // Act
            double actual = noteC.GetFrequency();

            // Assert
            Assert.AreEqual(expected, actual, 0.01);
        }

        [TestMethod]
        public void NoteC_GetFrequency_ReturnsCorrectFrequencyForOctave3()
        {
            // Arrange
            var noteC = new NoteC(3, NoteDuration.Quarter);
            double expected = 261.63 / 2; // 3-тя октава = 4-та / 2

            // Act
            double actual = noteC.GetFrequency();

            // Assert
            Assert.AreEqual(expected, actual, 0.01);
        }

        [TestMethod]
        public void NoteC_Clone_CreatesNewInstanceWithDifferentParameters()
        {
            // Arrange
            var original = new NoteC(4, NoteDuration.Quarter);

            // Act
            INote clone = original.Clone(6, NoteDuration.Whole);

            // Assert
            Assert.AreNotSame(original, clone);
            Assert.AreEqual(6, clone.Octave);
            Assert.AreEqual(NoteDuration.Whole, clone.Duration);
            Assert.AreEqual("C", clone.EnglishName);
        }

        [TestMethod]
        public void NoteA_BaseFrequency_Is440Hz()
        {
            // Arrange & Act
            var noteA = new NoteA();

            // Assert
            Assert.AreEqual(440.00, noteA.BaseFrequency, 0.01);
        }

        [TestMethod]
        public void AllNotes_HaveUniqueFrequencies()
        {
            // Arrange
            var noteC = new NoteC();
            var noteD = new NoteD();
            var noteE = new NoteE();
            var noteF = new NoteF();
            var noteG = new NoteG();
            var noteA = new NoteA();
            var noteB = new NoteB();

            // Assert
            Assert.AreNotEqual(noteC.BaseFrequency, noteD.BaseFrequency);
            Assert.AreNotEqual(noteD.BaseFrequency, noteE.BaseFrequency);
            Assert.AreNotEqual(noteE.BaseFrequency, noteF.BaseFrequency);
            Assert.AreNotEqual(noteF.BaseFrequency, noteG.BaseFrequency);
            Assert.AreNotEqual(noteG.BaseFrequency, noteA.BaseFrequency);
            Assert.AreNotEqual(noteA.BaseFrequency, noteB.BaseFrequency);
        }

        [TestMethod]
        public void Note_GetDurationInMs_WholeNote_Returns2000()
        {
            // Arrange
            var note = new NoteC(4, NoteDuration.Whole);

            // Act
            int duration = note.GetDurationInMs();

            // Assert
            Assert.AreEqual(2000, duration);
        }

        [TestMethod]
        public void Note_GetDurationInMs_HalfNote_Returns1000()
        {
            // Arrange
            var note = new NoteC(4, NoteDuration.Half);

            // Act
            int duration = note.GetDurationInMs();

            // Assert
            Assert.AreEqual(1000, duration);
        }

        [TestMethod]
        public void Note_GetDurationInMs_QuarterNote_Returns500()
        {
            // Arrange
            var note = new NoteC(4, NoteDuration.Quarter);

            // Act
            int duration = note.GetDurationInMs();

            // Assert
            Assert.AreEqual(500, duration);
        }

        [TestMethod]
        public void Note_ToString_ReturnsCorrectFormat()
        {
            // Arrange
            var note = new NoteC(5, NoteDuration.Half);

            // Act
            string result = note.ToString();

            // Assert
            Assert.IsTrue(result.Contains("До"));
            Assert.IsTrue(result.Contains("C"));
            Assert.IsTrue(result.Contains("5"));
            Assert.IsTrue(result.Contains("Половинна"));
        }

        [TestMethod]
        public void MusicLibraryManager_IsSingleton()
        {
            // Arrange & Act
            var instance1 = MusicLibraryManager.Instance;
            var instance2 = MusicLibraryManager.Instance;

            // Assert
            Assert.AreSame(instance1, instance2);
        }

        [TestMethod]
        public void MusicLibraryManager_GetNotePrototype_ReturnsCorrectNote()
        {
            // Arrange
            var manager = MusicLibraryManager.Instance;

            // Act
            var noteC = manager.GetNotePrototype("C");

            // Assert
            Assert.IsNotNull(noteC);
            Assert.AreEqual("C", noteC.EnglishName);
            Assert.AreEqual("До", noteC.Name);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void MusicLibraryManager_GetNotePrototype_ThrowsExceptionForInvalidNote()
        {
            // Arrange
            var manager = MusicLibraryManager.Instance;

            // Act
            manager.GetNotePrototype("X"); // Неіснуюча нота

            // Assert - очікується виняток
        }

        [TestMethod]
        public void MusicLibraryManager_HasNote_ReturnsTrueForValidNote()
        {
            // Arrange
            var manager = MusicLibraryManager.Instance;

            // Act
            bool hasC = manager.HasNote("C");
            bool hasX = manager.HasNote("X");

            // Assert
            Assert.IsTrue(hasC);
            Assert.IsFalse(hasX);
        }

        [TestMethod]
        public void MusicLibraryManager_GetPrototypesCount_Returns7()
        {
            // Arrange
            var manager = MusicLibraryManager.Instance;

            // Act
            int count = manager.GetPrototypesCount();

            // Assert
            Assert.AreEqual(7, count);
        }

        [TestMethod]
        public void NoteEquals_SameNoteSameParameters_ReturnsTrue()
        {
            // Arrange
            var note1 = new NoteC(5, NoteDuration.Half);
            var note2 = new NoteC(5, NoteDuration.Half);

            // Act & Assert
            Assert.AreEqual(note1, note2);
        }

        [TestMethod]
        public void NoteEquals_SameNoteDifferentOctave_ReturnsFalse()
        {
            // Arrange
            var note1 = new NoteC(5, NoteDuration.Half);
            var note2 = new NoteC(4, NoteDuration.Half);

            // Act & Assert
            Assert.AreNotEqual(note1, note2);
        }
    }
}