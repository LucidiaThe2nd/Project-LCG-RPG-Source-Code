using System;
using System.Collections.Generic;
using System.Linq;


namespace LCGRPG
{
    public class MissingCombatStateException : Exception
    {
        public MissingCombatStateException(EnumCombatState requestedType, IReadOnlyDictionary<EnumCombatState, FiniteCombatState> allStates)
            : base(ExceptionMessage(requestedType, allStates)) {}

        static string ExceptionMessage(EnumCombatState requestedState, IReadOnlyDictionary<EnumCombatState, FiniteCombatState> allStates)
        {
            string baseMessage = $"{requestedState} was not found in the {typeof(FiniteCombatState).Name} cache.\n\n";

            if (allStates.Count <= 0)
            {
                return
                baseMessage +
                $"No {typeof(FiniteCombatState).Name} states were found in the cache.";
            }

            string poolList = string.Join("\n", allStates.Keys.ToString());

            return
            baseMessage + 
            "Cached states:\n" + poolList;
        }
    }    
}