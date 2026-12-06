using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace LCGRPG
{    
    public class MissingPoolException : Exception
    {
        public MissingPoolException(Type requestedPool,
                                    IReadOnlyDictionary<Type, ObjectPool> registeredPools)
            : base(ExceptionMessage(requestedPool, registeredPools)) {}

        static string ExceptionMessage(Type requestedPool, IReadOnlyDictionary<Type, ObjectPool> registeredPools)
        {
            string baseMessage = $"{requestedPool.Name} was not found in the pool service.\n\n";

            if (registeredPools.Count <= 0)
            {
                return
                baseMessage +
                "No pools are registered in the Pool Service.";
            }

            string poolList = string.Join("\n", registeredPools.Keys.Select(type => type.Name));

            return
            baseMessage + 
            $"Registered pools:\n" + poolList;
        }
    }
}
