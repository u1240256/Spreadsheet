using SpreadsheetUtilities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using SS;
namespace SpreadsheetTests
{
    [TestClass]
    public class SpreadsheetTests
    {
        [TestMethod]
        public void TestConstructor()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
        }
        [TestMethod]
        public void TestGetNameOfAllNonEmptyCellsEmpty()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
            CollectionAssert.AreEqual(new List<string>(), (System.Collections.ICollection?)spreadsheet.GetNamesOfAllNonemptyCells());
        }
        [TestMethod]
        [ExpectedException(typeof(InvalidNameException))]
        public void TestInvalidNameNumberOnly()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
            spreadsheet.SetCellContents("1", 2);
        }
        [TestMethod]
        [ExpectedException(typeof(InvalidNameException))]
        public void TestInvalidNameSpecialSymbol()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
            spreadsheet.SetCellContents("_@", 2);
        }
        [TestMethod]
        [ExpectedException(typeof(InvalidNameException))]
        public void TestInvalidNameNull()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
            String str = null;
            spreadsheet.SetCellContents(str, 2);
        }
        [TestMethod]
        public void TestAddNewCellDouble()
        {
            Spreadsheet sheet = new Spreadsheet();
            ISet<string> result = sheet.SetCellContents("A1", 5);
            Assert.AreEqual(5.0,sheet.GetCellContents("A1"));
            Assert.IsTrue(result.SetEquals(new HashSet<string> { "A1" }));
        }
        [TestMethod]
        public void TestAddExistingCellDouble()
        {
            Spreadsheet sheet = new Spreadsheet();
            sheet.SetCellContents("A1", 5);
            ISet<string> result = sheet.SetCellContents("A1", 3);
            Assert.AreEqual(3.0, sheet.GetCellContents("A1"));
            Assert.IsTrue(result.SetEquals(new HashSet<string> { "A1" }));
        }
        [TestMethod]
        public void TestGetCellContentEmpty()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
            Assert.AreEqual("",spreadsheet.GetCellContents(""));
        }
        [TestMethod]
        public void TestGetCellContentCellDoesNotExist()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
            Assert.AreEqual("", spreadsheet.GetCellContents("a"));
        }
        [TestMethod]
        public void TestGetNameOfAllNonEmptyCellsNormalCase()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
            spreadsheet.SetCellContents("A1", 5);
            spreadsheet.SetCellContents("A2", 3);
            spreadsheet.SetCellContents("A3", 4);
            spreadsheet.SetCellContents("A2", "");
            List<string> expected = new List<string> { "A1", "A3" };
            IEnumerable<string> actual = spreadsheet.GetNamesOfAllNonemptyCells();
            Assert.IsTrue(new HashSet<string>(actual).SetEquals(new HashSet<string>(expected)));
        }
        [TestMethod]
        public void TestAddNewCellString()
        {
            Spreadsheet sheet = new Spreadsheet();
            ISet<string> result = sheet.SetCellContents("A1", "3");
            Assert.AreEqual("3", sheet.GetCellContents("A1"));
            Assert.IsTrue(result.SetEquals(new HashSet<string> { "A1" }));
        }
        [TestMethod]
        public void TestAddExistingCellString()
        {
            Spreadsheet sheet = new Spreadsheet();
            sheet.SetCellContents("A1", "2.0");
            ISet<string> result = sheet.SetCellContents("A1", "3");
            Assert.AreEqual("3", sheet.GetCellContents("A1"));
            Assert.IsTrue(result.SetEquals(new HashSet<string> { "A1" }));
        }
        [TestMethod]
        [ExpectedException(typeof(InvalidNameException))]
        public void TestSetCellContentsStringInvalidName()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
            spreadsheet.SetCellContents("1", "3");
        }
        [TestMethod]
        [ExpectedException(typeof(InvalidNameException))]
        public void TestSetCellContentsFormulaInvalidName()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
            spreadsheet.SetCellContents("2", new Formula("A + 2 + x"));
        }
        [TestMethod]
        [ExpectedException(typeof(CircularException))]
        public void TestSetCellContentsFormulaCirrcular()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
            spreadsheet.SetCellContents("A", new Formula("A + 2 + x"));
        }
        [TestMethod]
        public void TestSetCellContentsFormulaNormalCase()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
            ISet<string> result = spreadsheet.SetCellContents("A2", new Formula("B + 2 + x"));
            Assert.AreEqual(new Formula("B+2+x"), spreadsheet.GetCellContents("A2"));
            Assert.IsTrue(result.SetEquals(new HashSet<string> { "A2", "x", "B" }));
        }
        [TestMethod]
        public void TestSetCellContentsFormulaCellExist()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
            spreadsheet.SetCellContents("A2", new Formula("B + x"));
            ISet<string> result = spreadsheet.SetCellContents("A2", new Formula("B + 2 + x"));
            Assert.AreEqual(new Formula("B+2+x"), spreadsheet.GetCellContents("A2"));
            Assert.IsTrue(result.SetEquals(new HashSet<string> { "A2", "x", "B" }));
        }
    }
}