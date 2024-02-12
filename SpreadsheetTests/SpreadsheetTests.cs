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
        public void TestConstructor()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
        }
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
            spreadsheet.SetCellContents("1", 2);
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidNameException))]
        public void TestInvalidNameSpecialSymbol()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
            spreadsheet.SetCellContents("_@", 2);
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        public void TestAddNewCellDouble()
        {
            Spreadsheet sheet = new Spreadsheet();
            ISet<string> result = sheet.SetCellContents("A1", 5);
            Assert.AreEqual(5.0,sheet.GetCellContents("A1"));
            Assert.IsTrue(result.SetEquals(new HashSet<string> { "A1" }));
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        public void TestAddExistingCellDouble()
        {
            Spreadsheet sheet = new Spreadsheet();
            sheet.SetCellContents("A1", 5);
            ISet<string> result = sheet.SetCellContents("A1", 3);
            Assert.AreEqual(3.0, sheet.GetCellContents("A1"));
            Assert.IsTrue(result.SetEquals(new HashSet<string> { "A1" }));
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
        public void TestGetCellContentCellDoesNotExist()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
            Assert.AreEqual("", spreadsheet.GetCellContents("a"));
        }
        /// <summary>
        /// Test for when a cell's value/content is updated to empty. The cell shouldn't be included in GetNameOfAllNonEmptyCells.
        /// </summary>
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
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        public void TestAddNewCellString()
        {
            Spreadsheet sheet = new Spreadsheet();
            ISet<string> result = sheet.SetCellContents("A1", "3");
            Assert.AreEqual("3", sheet.GetCellContents("A1"));
            Assert.IsTrue(result.SetEquals(new HashSet<string> { "A1" }));
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        public void TestAddExistingCellString()
        {
            Spreadsheet sheet = new Spreadsheet();
            sheet.SetCellContents("A1", "2.0");
            ISet<string> result = sheet.SetCellContents("A1", "3");
            Assert.AreEqual("3", sheet.GetCellContents("A1"));
            Assert.IsTrue(result.SetEquals(new HashSet<string> { "A1" }));
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidNameException))]
        public void TestSetCellContentsStringInvalidName()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
            spreadsheet.SetCellContents("1", "3");
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidNameException))]
        public void TestSetCellContentsFormulaInvalidName()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
            spreadsheet.SetCellContents("2", new Formula("A + 2 + x"));
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(CircularException))]
        public void TestSetCellContentsFormulaCircular()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
            spreadsheet.SetCellContents("A", new Formula("A + 2 + x"));
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        public void TestSetCellContentsFormulaNormalCase()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
            ISet<string> result = spreadsheet.SetCellContents("A2", new Formula("B + 2 + x"));
            Assert.AreEqual(new Formula("B+2+x"), spreadsheet.GetCellContents("A2"));
            Assert.IsTrue(result.SetEquals(new HashSet<string> { "A2", "x", "B" }));
        }
        /// <summary>
        /// Title
        /// </summary>
        [TestMethod]
        public void TestSetCellContentsFormulaCellExist()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
            spreadsheet.SetCellContents("A2", new Formula("B + x"));
            ISet<string> result = spreadsheet.SetCellContents("A2", new Formula("B + 2 + x"));
            Assert.AreEqual(new Formula("B+2+x"), spreadsheet.GetCellContents("A2"));
            Assert.IsTrue(result.SetEquals(new HashSet<string> { "A2", "x", "B" }));
        }
        [TestMethod]
        public void TestSetCellContentsFormulaComplex()
        {
            Spreadsheet spreadsheet = new Spreadsheet();
            spreadsheet.SetCellContents("B", 2);
            spreadsheet.SetCellContents("x", "1");
            spreadsheet.SetCellContents("A2", new Formula("B + x"));
            spreadsheet.SetCellContents("A3", new Formula("A2 + B + x + 2 * 3"));
            ISet<string> result = spreadsheet.SetCellContents("A4", new Formula("A3"));
            Assert.AreEqual(new Formula("A3"), spreadsheet.GetCellContents("A4"));
            Assert.IsTrue(result.SetEquals(new HashSet<string> { "A4","A3", "A2","B", "x"}));
        }
    }
}