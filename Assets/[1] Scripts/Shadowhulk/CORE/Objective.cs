using System;

namespace Shadowhulk
{
    [Serializable]
    public class Objective
    {
        public string name;
        public bool completedStatus = false;

        public void Complete(){ completedStatus = true; }

        public static bool QueryAllObjectivesComplete(Objective[] objectives)
        {
            foreach(var objective in objectives){ if (objective.completedStatus == false) return false; }

            return true;
        }
    }
}