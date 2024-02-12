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
        public void TestGetCellContentCellDoesNotExist()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
            Assert.AreEqual("", spreadsheet.GetCellContents("a"));
        }
    }
}