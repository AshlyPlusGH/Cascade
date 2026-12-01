using System;
using System.Collections.Generic;

namespace Shadowhulk
{
    [Serializable]
    public class Objective
    {
        public string name;
        public List<ENUM_ObjectiveTag> tags;
        public Objective primary = null;
        public bool completedStatus = false;

        public void Complete(){ completedStatus = true; }

        public static bool QueryAllObjectivesComplete(List<Objective> objectives)
        {
            foreach(var objective in objectives){ if (objective.completedStatus == false) return false; }

            return true;
        }

        public Objective(string newName, List<ENUM_ObjectiveTag> newTags, Objective newPrimary = null)
        {
            name = newName;
            tags = new(newTags);
            if (newPrimary != null) primary = newPrimary;
        }
    }

    public enum ENUM_ObjectiveTag
    {
        None,
        Primary,
        Secondary
    }
}