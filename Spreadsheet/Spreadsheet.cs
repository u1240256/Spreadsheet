/// <summary>
/// Author:    Ethan D Nguyen
/// Partner:   None
/// Date:      02/18/2024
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
using System.Linq.Expressions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Channels;
using System.Xml;
using SpreadsheetUtilities;
using System.IO;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SS
{
    /// <inheritdoc />
    public class Spreadsheet : AbstractSpreadsheet
    {
        private Dictionary<string, Cell> cells;
        private DependencyGraph dependencyGraph;

        public override bool Changed { get; protected set; }

        /// <summary>
        /// This is the constructor for the SpreadSheet class and initializes cell dictionary and dependency graph.
        /// </summary>
        public Spreadsheet() : this(s => true, s => s, "default")
        {
            cells = new Dictionary<string, Cell>();
            dependencyGraph = new DependencyGraph();
        }
        /// <summary>
        /// This is the three argument constructor that allows the user to specify the valid rules, normalize form, and a version. 
        /// </summary>
        /// <param name="IsValid"> Additional rules to check variables against. </param> 
        /// <param name="Normalize"> A delegate to apply to valid cells to get them in standard form. </param>
        /// <param name="version"> The version of the spreadsheet. </param>
        public Spreadsheet(Func<string, bool> IsValid, Func<string, string> Normalize, string version) : base(IsValid, Normalize, version)
        {
            cells = new Dictionary<string, Cell>();
            dependencyGraph = new DependencyGraph();
            this.IsValid = IsValid;
            this.Normalize = Normalize;
            this.Version = version;
        }
        /// <summary>
        /// This is the four argument constructor that allows the user to pass through a valid filename, IsValid delegate, normalize delegate and the version. These parameters are assigned
        /// to the matching feature. 
        /// </summary>
        /// <param name="filename"> The file to build a new spreadsheet from. </param>
        /// <param name="IsValid"> A delegate adding more syntax rules to check with valid cell names. </param>
        /// <param name="Normalize"> A delegate to get the valid cell name in the standard form. </param>
        /// <param name="version"> The version of the spreadsheet. </param>
        /// <exception cref="SpreadsheetReadWriteException"></exception>
        public Spreadsheet(string filename, Func<string, bool> IsValid, Func<string, string> Normalize, string version) : base(IsValid, Normalize, version)
        {
            cells = new Dictionary<string, Cell>();
            dependencyGraph = new DependencyGraph();
            this.IsValid = IsValid;
            this.Normalize = Normalize;
            this.Version = version;

            string savedVersion = GetSavedVersion(filename);
            if (Version != savedVersion)
            { throw new SpreadsheetReadWriteException("Versions do not match."); }
            try
            {
                using (XmlReader reader = XmlReader.Create(filename))
                {
                    string cellName = "";
                    string cellContents = "";

                    while (reader.Read())
                    {
                        if (reader.IsStartElement())
                        {
                            switch (reader.Name)
                            {
                                case "cell":
                                    cellName = "";
                                    cellContents = "";
                                    break;

                                case "name":
                                    reader.Read();
                                    cellName = reader.Value;
                                    break;

                                case "contents":
                                    reader.Read();
                                    SetContentsOfCell(cellName, reader.Value);
                                    break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            { throw new SpreadsheetReadWriteException("Error opening the spreadsheet " + ex + ". The issue is " + ex.Message); }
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

            // Checks if the name follows IsValid's specifications.
            if (!IsValid(name))
            { throw new InvalidNameException(); }

            name = Normalize(name);

            if (cells.ContainsKey(name))
            { return cells[name].Contents; }
            return "";
        }

        /// <inheritdoc />
        /// Using non-nullable so only have to check if the name is invalid. 
        protected override IList<string> SetCellContents(string name, double number)
        {
            List<string> cellAndDependents = new List<string>();

            if (cells.ContainsKey(name))
            {
                dependencyGraph.ReplaceDependents(name, new List<string>());
                cells[name].Contents = number;
                cells[name].Value = number;
            }
            // If the cell doesn't exist, create a new cell.
            else
            { cells[name] = new Cell { Contents = number, Value = number }; }

            Changed = true;
            cellAndDependents = GetCellsToRecalculate(new HashSet<string> { name }).ToList();
            return cellAndDependents;
        }

        /// <inheritdoc />
        /// Using non-nullable so only have to check if the name is invalid. 
        protected override IList<string> SetCellContents(string name, string text)
        {
            List<string> cellAndDependents = new List<string>();

            if (cells.ContainsKey(name))
            {
                dependencyGraph.ReplaceDependents(name, new List<string>());
                cells[name].Contents = text;
                cells[name].Value = text;
            }
            // If the cell doesn't exist, create a new cell
            else
            { cells[name] = new Cell { Contents = text, Value = text }; }

            Changed = true;
            cellAndDependents = GetCellsToRecalculate(new HashSet<string> { name }).ToList();
            return cellAndDependents;
        }
        /// <inheritdoc />
        /// Using non-nullable so only have to check if the name is invalid. 
        protected override IList<string> SetCellContents(string name, Formula formula)
        {
            // Assigns cell dependency to variables it needs to retrieve, if any.
            IEnumerable<string> dependees = GetDirectDependents(name);
            List<string> temp = new List<string>(dependencyGraph.GetDependents(name));
            dependencyGraph.ReplaceDependents(name, formula.GetVariables());

            try
            {
                foreach (string var in formula.GetVariables())
                {
                    foreach (string varDependents in dependencyGraph.GetDependents(var))
                    {
                        GetCellsToRecalculate(varDependents);
                    }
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
                // Set Contents to the formula
                cells[name].Contents = formula;

                // Recalculate the Value property
                cells[name].Value = GetCellValue(name);
            }
            else
            {
                // If the cell doesn't exist, create a new cell
                cells[name] = new Cell
                {
                    Contents = formula,

                    // Calculate the initial value
                    Value = formula.Evaluate(s =>
                    {
                        object cellValue = GetCellValue(s);

                        if (cellValue is double)
                        {
                            return (double)cellValue;
                        }
                        else
                        {
                            throw new ArgumentException($"The value of cell {s} is not a double.");
                        }
                    })
                };
            }

            // The rest of your method remains unchanged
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
                {
                    cellAndDependents.Add(var);
                }

                foreach (string varDependents in dependencyGraph.GetDependents(var))
                {
                    cellAndDependents.Add(varDependents);
                }
            }

            Changed = true;
            return cellAndDependents.ToList();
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
            // The name is only valid if its first character is a letter.
            if (!Regex.IsMatch(name[0].ToString(), @"[a-zA-Z_](?: [a-zA-Z_]|\d)*"))
            { return false; }

            // Check the remaining characters if they are letters or digits. 
            for (int i = 1; i < name.Length; i++)
            {
                char currentCharacter = name[i];
                if (!Regex.IsMatch(currentCharacter.ToString(), @"^[a-zA-Z0-9]*$"))
                { return false; }
                // If a digit is found and it's not the last character in the string check that the characters after are numbers. 
                if (Regex.IsMatch(currentCharacter.ToString(), @"^[0-9]*$") && i != name.Length - 1)
                {
                    if (!Regex.IsMatch(name[i + 1].ToString(), @"^[0-9]*$"))
                    { return false; }
                }

            }
            // Check last character is a digit. 
            if (!Regex.IsMatch(name[name.Length - 1].ToString(), @"^[0-9]*$"))
            { return false; }

            return true;
        }
        /// <inheritdoc />
        public override IList<string> SetContentsOfCell(string name, string content)
        {
            // Checks if name is valid syntax.
            if (!IsValidCellName(name))
            { throw new InvalidNameException(); }

            // Checks if the name follows IsValid's specifications.
            if (!IsValid(name))
            { throw new InvalidNameException(); }

            string originalName = name;
            name = Normalize(name);
            List<string> cellAndDependents = new List<string>();

            // Checks to see if we should call SetCellContents double version. 
            if (double.TryParse(content, out double numberContent))
            {
                cellAndDependents = SetCellContents(name, numberContent).ToList();
            }
            // Checks to see if we should call SetCellContents formula version. 
            else if (content.StartsWith("="))
            {
                try
                {
                    Formula formula = new Formula(content.Substring(1), Normalize, IsValid);
                    cellAndDependents = SetCellContents(name, formula).ToList();
                }
                catch (FormulaFormatException)
                {
                    name = originalName;
                    throw new FormulaFormatException("Invalid formula syntax.");
                }
                catch (CircularException)
                {
                    name = originalName;
                    throw new CircularException();
                }
            }
            // Checks to see if we should call SetCellContents string version. 
            else
            {
                cellAndDependents = SetCellContents(name, content).ToList();
            }

            return cellAndDependents;
        }
        /// <inheritdoc />
        public override string GetSavedVersion(string filename)
        {
            try
            {
                using (XmlReader reader = XmlReader.Create(filename))
                {
                    while (reader.Read())
                    {
                        if (reader.IsStartElement())
                        {
                            string version = reader.GetAttribute("version");
                            return version;
                        }
                    }
                }
            }
            catch (Exception ex)
            { throw new SpreadsheetReadWriteException("Error opening the spreadsheet " + ex + ". The issue is " + ex.Message); }
            return "";
        }
        /// <inheritdoc />
        public override void Save(string filename)
        {
            if (!Changed) { return; };
            try
            {
                File.WriteAllText(filename, GetXML());
                Changed = false;
            }
            catch (Exception ex)
            { throw new SpreadsheetReadWriteException("Error saving the spreadsheet " + ex + ". The issue is " + ex.Message); }
        }
        /// <inheritdoc />
        public override string GetXML()
        {
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.Indent = true;
            settings.IndentChars = "  ";

            StringBuilder sb = new StringBuilder();
            using (XmlWriter writer = XmlWriter.Create(sb, settings))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement("Spreadsheet");
                writer.WriteAttributeString("version", Version);
                writer.WriteStartElement("Cells");

                foreach (var cell in cells)
                {
                    writer.WriteStartElement("cell");
                    writer.WriteElementString("name", cell.Key);

                    if (cell.Value.Contents is double)
                    {
                        writer.WriteElementString("contents", cell.Value.Contents.ToString());
                    }

                    else if (cell.Value.Contents is string)
                    {
                        writer.WriteElementString("contents", (string)cell.Value.Contents);
                    }

                    else if (cell.Value.Contents is Formula)
                    {
                        Formula formula = (Formula)cell.Value.Contents;
                        writer.WriteElementString("contents", "=" + formula.ToString());
                    }
                    writer.WriteEndElement();
                }

                writer.WriteEndElement();
                writer.WriteEndElement();
                writer.WriteEndDocument();
            }
            return sb.ToString();
        }
        /// <inheritdoc />
        public override object GetCellValue(string name)
        {
            // Checks if name is valid syntax.
            if (!IsValidCellName(name))
            { throw new InvalidNameException(); }

            // Checks if the name follows IsValid's specifications.
            if (!IsValid(name))
            { throw new InvalidNameException(); }

            name = Normalize(name);
            if (cells.ContainsKey(name))
            {
                if (cells[name].Contents is Formula)
                {
                    Formula formula = (Formula)cells[name].Contents;
                    object newValue = formula.Evaluate(s =>
                    {
                        object cellValue = GetCellValue(s);

                        if (cellValue is double)
                        {
                            return (double)cellValue;
                        }
                        else
                        {
                            throw new ArgumentException($"The value of cell {s} is not a double.");
                        }
                    });

                    
                    cells[name].Value = newValue;

                    return newValue;
                }
                else
                {
                    return cells[name].Value;
                }
            }
            return "";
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
}
