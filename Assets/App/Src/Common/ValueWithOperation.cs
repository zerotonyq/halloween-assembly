using System;

namespace App.Common
{
    [Serializable]
    public struct ValueWithOperation
    {
        public readonly int Value;
        public readonly OperationType Operation;

        public ValueWithOperation(int value, OperationType operation)
        {
            Value = value;
            Operation = operation;
        }
    }
}