/// <summary>
/// Author:    Ethan D Nguyen
/// Partner:   None
/// Date:      02/11/2024
/// Course:    CS 3500, University of Utah, School of Computing
/// Copyright: CS 3500 and Ethan Nguyen - This work may not 
///            be copied for use in Academic Coursework.
///
/// I, Ethan Nguyen, certify that I wrote this code from some basic starter code given and
/// did not copy it in part or whole from another source.  All 
/// references used in the completion of the assignments are cited 
/// in my README file.
///
/// File Contents
/// Contains code for Spreadsheet test class.  
/// </summary>
using SpreadsheetUtilities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using SS;
using System.Xml;
namespace SpreadsheetTests
{
    /// <summary>
    /// The test for Spreadsheet.
    /// </summary>
    [TestClass]
    public class SpreadsheetTests
    {
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        public void TestGetNameOfAllNonEmptyCellsEmpty()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
            CollectionAssert.AreEqual(new List<string>(), (System.Collections.ICollection?)spreadsheet.GetNamesOfAllNonemptyCells());
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidNameException))]
        public void TestInvalidNameNumberOnly()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
            spreadsheet.SetContentsOfCell("1", "2");
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidNameException))]
        public void TestInvalidNameSpecialSymbol()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
            spreadsheet.SetContentsOfCell("as@2", "2");
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        public void TestAddNewCellDouble()
        {
            Spreadsheet sheet = new Spreadsheet();
            IList<string> result = sheet.SetContentsOfCell("A1", "5");
            Assert.AreEqual(5.0,sheet.GetCellContents("A1"));

            CollectionAssert.AreEqual(new List<string> { "A1" }, (System.Collections.ICollection?)result);
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        public void TestAddExistingCellDouble()
        {
            Spreadsheet sheet = new Spreadsheet();
            sheet.SetContentsOfCell("A1", "5");
            IList<string> result = sheet.SetContentsOfCell("A1", "3");
            Assert.AreEqual(3.0, sheet.GetCellContents("A1"));
            CollectionAssert.AreEqual(new List<string> { "A1" }, (System.Collections.ICollection?)result);
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidNameException))]
        public void TestGetCellContentEmpty()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
            spreadsheet.GetCellContents("");
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidNameException))]
        public void TestGetCellContentCellDoesNotExist()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
            spreadsheet.GetCellContents("a");
        }
        /// <summary>
        /// Test for when a cell's value/content is updated to empty. The cell shouldn't be included in GetNameOfAllNonEmptyCells.
        /// </summary>
        [TestMethod]
        public void TestGetNameOfAllNonEmptyCellsNormalCase()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
            spreadsheet.SetContentsOfCell("A1", "5");
            spreadsheet.SetContentsOfCell("A2", "3");
            spreadsheet.SetContentsOfCell("A3", "4");
            spreadsheet.SetContentsOfCell("A2", "");
            List<string> expected = new List<string> { "A1", "A3" };
            IEnumerable<string> actual = spreadsheet.GetNamesOfAllNonemptyCells();
            Assert.IsTrue(new HashSet<string>(actual).SetEquals(new HashSet<string>(expected)));
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        public void TestAddNewCellString()
        {
            Spreadsheet sheet = new Spreadsheet();
            IList<string> result = sheet.SetContentsOfCell("A1", "a3");
            Assert.AreEqual("a3", sheet.GetCellContents("A1"));
            CollectionAssert.AreEqual(new List<string> { "A1" }, (System.Collections.ICollection?)result);
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        public void TestAddExistingCellString()
        {
            Spreadsheet sheet = new Spreadsheet();
            sheet.SetContentsOfCell("A1", "2.0");
            IList<string> result = sheet.SetContentsOfCell("A1", "a3");
            Assert.AreEqual("a3", sheet.GetCellContents("A1"));
            CollectionAssert.AreEqual(new List<string> { "A1" }, (System.Collections.ICollection?)result);
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidNameException))]
        public void TestSetCellContentsStringInvalidName()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
            spreadsheet.SetContentsOfCell("a1a", "3");
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidNameException))]
        public void TestSetCellContentsFormulaInvalidName()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
            spreadsheet.SetContentsOfCell("2", "=A + 2 + x");
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(CircularException))]
        public void TestSetCellContentsFormulaCircular()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
            spreadsheet.SetContentsOfCell("A2", "=A2 + 2 + x2");
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        public void TestSetCellContentsFormulaNormalCase()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
            IList<string> result = spreadsheet.SetContentsOfCell("A2", "=B1 + 2 + x1");
            Assert.AreEqual(new Formula("B1+2+x1"), spreadsheet.GetCellContents("A2"));
            CollectionAssert.AreEqual(new List<string> { "A2" }, (System.Collections.ICollection?)result);
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        public void TestSetCellContentsFormulaCellExist()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
            spreadsheet.SetContentsOfCell("A2", "=B2 + x2");
            IList<string> result = spreadsheet.SetContentsOfCell("A2", "=B1 + 2 + x1");
            Assert.AreEqual(new Formula("B1+2+x1"), spreadsheet.GetCellContents("A2"));
            CollectionAssert.AreEqual(new List<string> { "A2" }, (System.Collections.ICollection?)result);
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        public void TestSetCellContentsFormulaComplex()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
            spreadsheet.SetContentsOfCell("B1", "2");
            spreadsheet.SetContentsOfCell("x1", "3");
            spreadsheet.SetContentsOfCell("A2", "=B1 + x1");
            spreadsheet.SetContentsOfCell("A3", "=A2 + B1 + x1 + 2 * 3");
            IList<string> result = spreadsheet.SetContentsOfCell("A4", "=A3");
            Assert.AreEqual(new Formula("A3"), spreadsheet.GetCellContents("A4"));
            CollectionAssert.AreEqual((System.Collections.ICollection?)result,(new List<string> { "A4","A3", "A2","B1", "x1"}));
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidNameException))]
        public void TestGetCellContentsIsValidFails()
        {
            Spreadsheet spreadsheet = new Spreadsheet(s => false, s=> s, "1");
            spreadsheet.GetCellContents("A3");
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        public void TestGetCellContentsNormalCase()
        {
            Spreadsheet spreadsheet = new Spreadsheet(s => true, s => s, "1");
            spreadsheet.SetContentsOfCell("A3", "stop");
            Assert.AreEqual("stop", spreadsheet.GetCellContents("A3"));
            spreadsheet.SetContentsOfCell("A3", "2.0");
            Assert.AreEqual(2.0, spreadsheet.GetCellContents("A3"));
            Assert.AreEqual("", spreadsheet.GetCellContents("A4"));
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        public void TestSetCellContentsFormulaComplexV2()
        {
            Spreadsheet spreadsheet = new Spreadsheet(s => true, s => s, "1");
            spreadsheet.SetContentsOfCell("B1", "2");
            spreadsheet.SetContentsOfCell("x1", "3");
            spreadsheet.SetContentsOfCell("A2", "=B1 + x1");
            spreadsheet.SetContentsOfCell("A3", "=A2 + B1 + x1 + 2 * 3");
            spreadsheet.SetContentsOfCell("A4", "=A3");
            IList<string> result = spreadsheet.SetContentsOfCell("A2", "=B1 + x1 + 5");
            Assert.AreEqual(10.0, spreadsheet.GetCellValue("A2"));
            CollectionAssert.AreEqual((System.Collections.ICollection?)result, (new List<string> { "A2", "A3", "A4", "B1", "x1" }));
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidNameException))]
        public void TestInvalidCellNameNextTokenInvalid()
        {
            Spreadsheet spreadsheet = new Spreadsheet(s => true, s => s, "1");
            spreadsheet.SetContentsOfCell("A@1", "2");
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidNameException))]
        public void TestInvalidCellNameNumberBetweenLetters()
        {
            Spreadsheet spreadsheet = new Spreadsheet(s => true, s => s, "1");
            spreadsheet.SetContentsOfCell("A1A1", "2");
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidNameException))]
        public void TestInvalidCellNameEndsWithLetter()
        {
            Spreadsheet spreadsheet = new Spreadsheet(s => true, s => s, "1");
            spreadsheet.SetContentsOfCell("A1A", "2");
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        public void TestValidCellNameNormalCase()
        {
            Spreadsheet spreadsheet = new Spreadsheet(s => true, s => s, "1");
            spreadsheet.SetContentsOfCell("A1111111", "2");
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidNameException))]
        public void TestSetContentsOfCellIsValidFalse()
        {
            Spreadsheet spreadsheet = new Spreadsheet(s => false, s => s, "1");
            spreadsheet.SetContentsOfCell("A1111111", "2");
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestFormulaFormatException()
        {
            Spreadsheet spreadsheet = new Spreadsheet(s => true, s => s, "1");
            spreadsheet.SetContentsOfCell("A1111111", "=2@");
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidNameException))]
        public void TestGetCellValueInvalidName()
        {
            Spreadsheet spreadsheet = new Spreadsheet(s => true, s => s, "1");
            spreadsheet.GetCellValue("A");
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidNameException))]
        public void TestGetCellValueIsValidFalse()
        {
            Spreadsheet spreadsheet = new Spreadsheet(s => false, s => s, "1");
            spreadsheet.GetCellValue("A1");
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        public void TestSaveCalledOnNoChanges()
        {
            Spreadsheet ss = new Spreadsheet();
            Assert.IsFalse(ss.Changed);
            ss.Save("save.txt");
            Assert.IsFalse(ss.Changed);
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(SpreadsheetReadWriteException))]
        public void TestSaveThrows()
        {
            Spreadsheet ss = new Spreadsheet();
            ss.SetContentsOfCell("A2", "=3+3");
            ss.Save("");
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        public void TestSaveNormalCase()
        {
            Spreadsheet ss = new Spreadsheet(s => true, s => s, "1");
            ss.SetContentsOfCell("A2", "=3+3");
            ss.SetContentsOfCell("A3", "3");
            ss.SetContentsOfCell("A4", "a");
            Assert.IsTrue(ss.Changed);
            ss.Save("save.txt");
            Assert.IsFalse(ss.Changed);
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(SpreadsheetReadWriteException))]
        public void TestSaveThrowsEdgeCase()
        {
            Spreadsheet ss = new Spreadsheet();
            ss.SetContentsOfCell("A2", "=3+3");
            ss.Save("/some/nonsense/path.xml");
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        public void TestConstructorFourArguments()
        {
            using (XmlWriter writer = XmlWriter.Create("save.txt")) 
            {
                writer.WriteStartDocument();
                writer.WriteStartElement("spreadsheet");
                writer.WriteAttributeString("version", "1");

                writer.WriteStartElement("cell");
                writer.WriteElementString("name", "A1");
                writer.WriteElementString("contents", "hello");
                writer.WriteEndElement();

                writer.WriteEndElement();
                writer.WriteEndDocument();
            }
            AbstractSpreadsheet ss = new Spreadsheet("save.txt", s => true, s => s, "1");
            Assert.AreEqual("hello", ss.GetCellContents("A1"));
            Assert.AreEqual("hello", ss.GetCellValue("A1"));
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(SpreadsheetReadWriteException))]
        public void TestConstructorFourArgumentsInvalidCellName()
        {
            using (XmlWriter writer = XmlWriter.Create("save.txt"))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement("spreadsheet");
                writer.WriteAttributeString("version", "1");

                writer.WriteStartElement("cell");
                writer.WriteElementString("name", "A");
                writer.WriteElementString("contents", "hello");
                writer.WriteEndElement();

                writer.WriteEndElement();
                writer.WriteEndDocument();
            }
            AbstractSpreadsheet ss = new Spreadsheet("save.txt", s => true, s => s, "1");
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(SpreadsheetReadWriteException))]
        public void TestConstructorFourArgumentsInvalidCellContent()
        {
            using (XmlWriter writer = XmlWriter.Create("save.txt"))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement("spreadsheet");
                writer.WriteAttributeString("version", "1");

                writer.WriteStartElement("cell");
                writer.WriteElementString("name", "A");
                writer.WriteElementString("contents", "@");
                writer.WriteEndElement();

                writer.WriteEndElement();
                writer.WriteEndDocument();
            }
            AbstractSpreadsheet ss = new Spreadsheet("save.txt", s => true, s => s, "1");
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(SpreadsheetReadWriteException))]
        public void TestConstructorFourArgumentsInvalidCellContentFormula()
        {
            using (XmlWriter writer = XmlWriter.Create("save.txt"))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement("spreadsheet");
                writer.WriteAttributeString("version", "1");

                writer.WriteStartElement("cell");
                writer.WriteElementString("name", "A1");
                writer.WriteElementString("contents", "=1.a");
                writer.WriteEndElement();

                writer.WriteEndElement();
                writer.WriteEndDocument();
            }
            AbstractSpreadsheet ss = new Spreadsheet("save.txt", s => true, s => s, "1");
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(SpreadsheetReadWriteException))]
        public void TestConstructorFourArgumentsVersionMismatch()
        {
            using (XmlWriter writer = XmlWriter.Create("save.txt"))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement("spreadsheet");
                writer.WriteAttributeString("version", "1");

                writer.WriteStartElement("cell");
                writer.WriteElementString("name", "A1");
                writer.WriteElementString("contents", "hello");
                writer.WriteEndElement();

                writer.WriteEndElement();
                writer.WriteEndDocument();
            }
            AbstractSpreadsheet ss = new Spreadsheet("save.txt", s => true, s => s, "1.");
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        public void TestGetSavedVersionNormalCase()
        {
            using (XmlWriter writer = XmlWriter.Create("save.txt"))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement("spreadsheet");
                writer.WriteAttributeString("version", "1");

                writer.WriteStartElement("cell");
                writer.WriteElementString("name", "A1");
                writer.WriteElementString("contents", "hello");
                writer.WriteEndElement();

                writer.WriteEndElement();
                writer.WriteEndDocument();
            }
            AbstractSpreadsheet ss = new Spreadsheet("save.txt", s => true, s => s, "1");
            Assert.AreEqual("hello", ss.GetCellContents("A1"));
            Assert.AreEqual("hello", ss.GetCellValue("A1"));
            Assert.AreEqual("1", ss.GetSavedVersion("save.txt"));
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        public void TestGetSavedVersionEdgeCase()
        {
            using (XmlWriter writer = XmlWriter.Create("save.txt"))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement("spreadsheet");
               

                writer.WriteStartElement("cell");
                writer.WriteElementString("name", "A1");
                writer.WriteElementString("contents", "hello");
                writer.WriteEndElement();

                writer.WriteEndElement();
                writer.WriteEndDocument();
            }
            AbstractSpreadsheet ss = new Spreadsheet();
            Assert.AreEqual(null, ss.GetSavedVersion("save.txt"));
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(SpreadsheetReadWriteException))]
        public void TestGetSavedVersionThrow()
        {
            using (XmlWriter writer = XmlWriter.Create("save.txt"))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement("spreadsheet");


                writer.WriteStartElement("cell");
                writer.WriteElementString("name", "A1");
                writer.WriteElementString("contents", "hello");
                writer.WriteEndElement();

                writer.WriteEndElement();
                writer.WriteEndDocument();
            }
            AbstractSpreadsheet ss = new Spreadsheet();
            ss.GetSavedVersion("save");
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(SpreadsheetReadWriteException))]
        public void TestGetSavedVersionRandomPath()
        {
            AbstractSpreadsheet ss = new Spreadsheet();
            ss.GetSavedVersion("/some/nonsense/path.xml");
        }
    }
}