using System;
using System.Collections.Generic;

namespace SpecialMachineApp
{
    class MachineNameComparer : IComparer<SpecialMachine>
    {
        public int Compare(SpecialMachine? first, SpecialMachine? second)
        {
            if (first == null && second == null)
                return 0;
            if (first == null)
                return -1;
            if (second == null)
                return 1;

            int result = string.Compare(first.Name, second.Name, StringComparison.CurrentCulture);
            if (result == 0)
                result = string.Compare(first.Number, second.Number, StringComparison.Ordinal);

            return result;
        }
    }
}
