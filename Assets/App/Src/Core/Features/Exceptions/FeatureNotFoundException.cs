using System;

namespace App.Core.Features.Exceptions
{
    public class FeatureNotFoundException : Exception
    {
        public FeatureNotFoundException() : base("There is no feature with such type")
        {
        }

    }
}