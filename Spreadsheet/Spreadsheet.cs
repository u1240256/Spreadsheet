using System;
using System.Collections.Generic;
using System.Linq;
using SpreadsheetUtilities;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SS
{
    public class Spreadsheet : AbstractSpreadsheet
    {
        private Dictionary<string, Cell> cells;
        private DependencyGraph dependencyGraph;
        private Formula formula;
        public Spreadsheet()
        {
            cells = new Dictionary<string, Cell>();
            dependencyGraph = new DependencyGraph();
            formula = new Formula("");
        }

        public override IEnumerable<string> GetNamesOfAllNonemptyCells()
        {
            List<string> nonEmptyCellNames = new List<string>();

            foreach (var cell in cells)
            {
                if (!string.IsNullOrEmpty(cell.Value.Contents.ToString()))
                { nonEmptyCellNames.Add(cell.Key);}
            }
            return nonEmptyCellNames;

        }
        public override object GetCellContents(string name)
        {
            if (cells.ContainsKey(name))
            { return cells[name].Contents;}
            return "";
        }


        public override ISet<string> SetCellContents(string name, double number)
        {
            // Checks if name is null or empty.
            if (!IsValidCellName(name))
                { throw new InvalidNameException();}
            // note for later name cant be null because of private helper method and number can be null
            // but will be caught if it is assigned to content/value as these are non-nullable.
            // still need to check for valid name somehow
            if (cells.ContainsKey(name))
            {
                cells[name].Contents = number;
                cells[name].Value = number;
            }
            // If the cell doesn't exist, create a new cell.
            else
            {
                cells[name] = new Cell { Contents = number, Value = number };
            }
            HashSet<string> cellAndDependents = new HashSet<string>(GetCellsToRecalculate(name));
            return cellAndDependents;
        }

        public override ISet<string> SetCellContents(string name, string text)
        {
            // Checks if name is null or empty.
            if (!IsValidCellName(name))
            { throw new InvalidNameException(); }

            if (cells.ContainsKey(name))
            {
                cells[name].Contents = text;
                cells[name].Value = text;
            }
            // If the cell doesn't exist, create a new cell
            else
            {
                cells[name] = new Cell { Contents = text, Value = text };
            }
            HashSet<string> cellAndDependents = new HashSet<string>(GetCellsToRecalculate(name));
            return cellAndDependents;
        }
        // case one no vars
        // case two vars
        //  formula with var check dependencies return the name of the var and whatever cell it depends on?
        // cell dependency large case
        // new cells should never have anything dependent on it.
        // check dependents and dependees
        public override ISet<string> SetCellContents(string name, Formula formula)
        {
            // Checks if name is null or empty.
            if (!IsValidCellName(name))
            { throw new InvalidNameException(); }
            //Checks formula is not null.
            if(!formula.Equals(null)) 
            { throw new ArgumentNullException(); }

            if (cells.ContainsKey(name))
            {
                cells[name].Contents = name;
                cells[name].Value = formula.Evaluate(variable =>
                {
                    if (double.TryParse(variable, out double variableValue))
                    {return variableValue;}
                    return 1;
                });
            }
            // If the cell doesn't exist, create a new cell.
            else
            {
                cells[name] = new Cell { Contents = name, Value = formula.Evaluate(Lookup(variable_name)) };
            }

            HashSet<string> cellAndDependents = new HashSet<string>(GetCellsToRecalculate(name));
            return cellAndDependents;
        }

        protected override IEnumerable<string> GetDirectDependents(string name)
        {
            // Implement the method to get direct dependents of a cell
            // Return an enumeration of cell names
            throw new NotImplementedException();
        }

        private bool IsValidCellName(string name)
        {
            // The cell's name has to have at least one character.
            if (name == null)
            {
                return false;
            }

            // The name is only valid if its first character is an underscore or a letter.
            char firstChararcter = name[0];
            if (!char.IsLetter(firstChararcter) && firstChararcter != '_')
            {
                return false;
            }

            // Check the remaining characters if they are underscores and/or letters and/or digits. 
            for (int i = 1; i < name.Length; i++)
            {
                char currentChararcter = name[i];
                if (!char.IsLetterOrDigit(currentChararcter) && currentChararcter != '_')
                {
                    return false;
                }
            }

            return true;
        }
    }
    public class Cell
        {
            public object Contents { get; set; }
            public object Value { get; set; }
            // You may need additional properties or methods here based on your requirements
        }

}
