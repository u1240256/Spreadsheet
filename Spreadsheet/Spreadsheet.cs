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
/// Contains code for Spreadsheet class.  
/// </summary>
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Channels;
using SpreadsheetUtilities;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SS
{
    /// <inheritdoc />
    public class Spreadsheet : AbstractSpreadsheet
    {
        private Dictionary<string, Cell> cells;
        private DependencyGraph dependencyGraph;

        public override bool Changed { get => throw new NotImplementedException(); protected set => throw new NotImplementedException(); }

        /// <summary>
        /// This is the constructor for the SpreadSheet class and passes values for the variables cell and dependency graph.
        /// </summary>
        public Spreadsheet()
        {
            cells = new Dictionary<string, Cell>();
            dependencyGraph = new DependencyGraph();
        }
        /// <inheritdoc />
        public override IEnumerable<string> GetNamesOfAllNonemptyCells()
        {
            List<string> nonEmptyCellNames = new List<string>();

            foreach (var cell in cells)
            {
                if (!string.IsNullOrEmpty(cell.Value.Contents.ToString()))
                { nonEmptyCellNames.Add(cell.Key); }
            }
            return nonEmptyCellNames;

        }
        /// <inheritdoc />
        public override object GetCellContents(string name)
        {
            // Checks if name is valid syntax.
            if (!IsValidCellName(name))
            { throw new InvalidNameException(); }

            if (cells.ContainsKey(name))
            { return cells[name].Contents; }
            return "";
        }

        /// <inheritdoc />
        /// Using non-nullable so only have to check if the name is invalid. 
        public override ISet<string> SetCellContents(string name, double number)
        {
            // Checks if name is valid syntax.
            if (!IsValidCellName(name))
            { throw new InvalidNameException(); }

            HashSet<string> cellAndDependents = new HashSet<string>();

            if (cells.ContainsKey(name))
            {
                dependencyGraph.ReplaceDependents(name, new List<string>());
                cells[name].Contents = number;
                cells[name].Value = number;
            }
            // If the cell doesn't exist, create a new cell.
            else
            { cells[name] = new Cell { Contents = number, Value = number }; }

            cellAndDependents = new HashSet<string>(GetCellsToRecalculate(name));
            return cellAndDependents;
        }

        /// <inheritdoc />
        /// Using non-nullable so only have to check if the name is invalid. 
        public override ISet<string> SetCellContents(string name, string text)
        {
            // Checks if name is valid syntax.
            if (!IsValidCellName(name))
            { throw new InvalidNameException(); }

            HashSet<string> cellAndDependents = new HashSet<string>();
            if (cells.ContainsKey(name))
            {
                dependencyGraph.ReplaceDependents(name, new List<string>());
                cells[name].Contents = text;
                cells[name].Value = text;
            }
            // If the cell doesn't exist, create a new cell
            else
            { cells[name] = new Cell { Contents = text, Value = text }; }

            cellAndDependents = new HashSet<string>(GetCellsToRecalculate(name));
            return cellAndDependents;
        }
        /// <inheritdoc />
        /// Using non-nullable so only have to check if the name is invalid. 
        public override ISet<string> SetCellContents(string name, Formula formula)
        {
            // Checks if name is valid syntax.
            if (!IsValidCellName(name))
            { throw new InvalidNameException(); }

            // Assigns cell dependency to variables it needs to retrieve, if any.
            IEnumerable<string> dependees = GetDirectDependents(name);
            List<string> temp = new List<string>(dependencyGraph.GetDependents(name));
            dependencyGraph.ReplaceDependents(name, formula.GetVariables());

            try
            {
                foreach (string var in formula.GetVariables())
                {
                    foreach (string varDependents in dependencyGraph.GetDependents(var))
                    { GetCellsToRecalculate(varDependents); }

                }
            }
            catch (CircularException)
            {
                dependencyGraph.ReplaceDependents(name, temp);
                throw new CircularException();
            }
            foreach (string oldDependee in dependees)
            {
                dependencyGraph.AddDependency(oldDependee, name);
            }
            if (cells.ContainsKey(name))
            {
                cells[name].Contents = formula;
                cells[name].Value = dependencyGraph.GetDependents(name);
            }
            // If the cell doesn't exist, create a new cell
            else
            { cells[name] = new Cell { Contents = formula, Value = dependencyGraph.GetDependents(name) }; }
            HashSet<string> cellAndDependents = new HashSet<string>();
            cellAndDependents.Add(name);
            Queue<string> dependeesQueue = new Queue<string>(dependees);

            // Traverse through all branches of dependees until none are left.
            while (dependeesQueue.Count > 0)
            {
                string dependee = dependeesQueue.Dequeue();
                cellAndDependents.Add(dependee);

                foreach (string dependeeOfDependee in dependencyGraph.GetDependees(dependee))
                {
                    if (!cellAndDependents.Contains(dependeeOfDependee))
                    {
                        dependeesQueue.Enqueue(dependeeOfDependee);
                    }
                }
            }

            // Next add the variables and their dependents. 
            foreach (string var in formula.GetVariables())
            {
                // Don't add a variable to the set if it hasn't been defined in the spreadsheet yet. 
                if (cells.ContainsKey(var))
                {cellAndDependents.Add(var);}

                foreach (string varDependents in dependencyGraph.GetDependents(var))
                    { cellAndDependents.Add(varDependents); }
                }
            

            return cellAndDependents;
        }
        /// <inheritdoc />
        protected override IEnumerable<string> GetDirectDependents(string name)
        { return dependencyGraph.GetDependees(name); }
        /// <summary>
        /// This private method checks the syntax of strings passed through methods in spreadsheet. Valid syntax is if the first character is a variable/underscore.
        /// While any additional characters (if any) are underscores, letters, or digits. No values can be null as they are non-nullable and a string can be empty 
        /// but will return false. If the syntax rules are obeyed true is returned; false otherwise.
        /// </summary>
        /// <param name="name"> The string to check against syntax rules. </param>
        /// <returns> true if no rules are violated; false otherwise </returns>
        private bool IsValidCellName(string name)
        {
            if (name == "")
            { return false; }
            // The name is only valid if its first character is an underscore or a letter.
            if (!Regex.IsMatch(name[0].ToString(), @"^[a-zA-Z_]$"))
            { return false; }

            // Check the remaining characters if they are underscores and/or letters and/or digits. 
            for (int i = 1; i < name.Length; i++)
            {
                char currentChararcter = name[i];
                if (!Regex.IsMatch(currentChararcter.ToString(), @"^[a-zA-Z0-9_]*$"))
                { return false; }
            }
            return true;
        }

        public override IList<string> SetContentsOfCell(string name, string content)
        {
            throw new NotImplementedException();
        }

        public override string GetSavedVersion(string filename)
        {
            throw new NotImplementedException();
        }

        public override void Save(string filename)
        {
            throw new NotImplementedException();
        }

        public override string GetXML()
        {
            throw new NotImplementedException();
        }

        public override object GetCellValue(string name)
        {
            throw new NotImplementedException();
        }
    }
    /// <summary>
    /// A class to represent a cell with a value(s) and a content.
    /// </summary>
    public class Cell
    {
        /// <summary>
        /// The contents of a cell can be a string, double or formula. This method sets or gets the cell's content.
        /// </summary>
        public object Contents { get; set; }
        /// <summary>
        /// The values of a cell a string, double, or formula error. This method gets or sets the cell's value.
        /// </summary>
        public object Value { get; set; }
    }

}
