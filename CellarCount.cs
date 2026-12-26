using System;
using System.Text;
using StardewValley;
using StardewValley.Locations;

namespace FarmComputersCheckCellars;
    public class CellarCount
    {
        public int GetNumberOfMachinesReadyForHarvest()
        {
            int count = 0;

            Utility.ForEachLocation((location) =>
            {
                if (location is Cellar || location.Name.StartsWith("Cellar", StringComparison.OrdinalIgnoreCase))
                {
                    foreach (var obj in location.objects.Values)
                    {
                        if (obj.IsConsideredReadyMachineForComputer())
                    {
                        count++;
                    }
                }
            }
            return true;
        });

        return count;
        }

        public string GetComputerIntro()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("Cellar Scan Analysis:^---------------^");
            sb.Append(Game1.content.LoadString("Strings\\StringsFromCSFiles:FarmComputer_MachinesReady", GetNumberOfMachinesReadyForHarvest()));
            return sb.ToString();
        }
    }