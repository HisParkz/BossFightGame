using System;
using UnityEngine;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
public class ShowIfAttribute : PropertyAttribute
{
    public string ConditionFieldName { get; }
    public int ExpectedIntValue { get; }
    public bool ExpectedBoolValue { get; }
    public bool IsBoolCondition { get; }

    public ShowIfAttribute(string conditionFieldName, int expectedEnumOrIntValue)
    {
        ConditionFieldName = conditionFieldName;
        ExpectedIntValue = expectedEnumOrIntValue;
        IsBoolCondition = false;
    }

    public ShowIfAttribute(string conditionFieldName, bool expectedBoolValue)
    {
        ConditionFieldName = conditionFieldName;
        ExpectedBoolValue = expectedBoolValue;
        IsBoolCondition = true;
    }
}