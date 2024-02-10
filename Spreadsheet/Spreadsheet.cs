using System;
using System.Collections.Generic;
using System.Linq;
using SpreadsheetUtilities;

namespace SS
{
    public class Spreadsheet : AbstractSpreadsheet
    {
        private Dictionary<string, Cell> cells;

        public Spreadsheet()
        {
            cells = new Dictionary<string, Cell>();
        }

        public override IEnumerable<string> GetNamesOfAllNonemptyCells()
        {
            return cells.Where(cell => !string.IsNullOrEmpty(cell.Value.Contents?.ToString())).Select(cell => cell.Key);
        }
        public override object GetCellContents(string name)
        {
            if (cells.ContainsKey(name))
            {
                return cells[name].Contents;
            }
            return "";
        }


        public override ISet<string> SetCellContents(string name, double number)
        {
            // Implement the method to set cell contents for a double
            // Update cell or create a new cell if it doesn't exist
            // Return the set of affected cells
            throw new NotImplementedException();
        }

        public override ISet<string> SetCellContents(string name, string text)
        {
            // Implement the method to set cell contents for a string
            // Update cell or create a new cell if it doesn't exist
            // Return the set of affected cells
            throw new NotImplementedException();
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

        protected override IEnumerable<string> GetCellsToRecalculate(ISet<string> names)
        {
            // Implement the method to get cells to recalculate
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

        internal class Cell
        {
            public object Contents { get; set; }
            public object Value { get; set; }
            // You may need additional properties or methods here based on your requirements
        }
    }
}
