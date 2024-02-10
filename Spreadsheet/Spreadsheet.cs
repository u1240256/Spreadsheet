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
        public Spreadsheet()
        {
            cells = new Dictionary<string, Cell>();
            dependencyGraph = new DependencyGraph();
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

        public override ISet<string> SetCellContents(string name, Formula formula)
        {
            // Implement the method to set cell contents for a formula
            // Update cell or create a new cell if it doesn't exist
            // Return the set of affected cells
            throw new NotImplementedException();
        }

        protected override IEnumerable<string> GetDirectDependents(string name)
        {
            // Implement the method to get direct dependents of a cell
            // Return an enumeration of cell names
            throw new NotImplementedException();
        }

        private void Visit(string start, string name, ISet<string> visited, LinkedList<string> changed)
        {
            visited.Add(name);
            foreach (var n in GetDirectDependents(name))
            {
                if (n.Equals(start))
                {
                    throw new CircularException();
                }
                else if (!visited.Contains(n))
                {
                    Visit(start, n, visited, changed);
                }
            }
            changed.AddFirst(name);
        }
        private bool IsValidCellName(string name)
        {
            // The cell's name has to have at least one character.
            if (string.IsNullOrEmpty(name))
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
