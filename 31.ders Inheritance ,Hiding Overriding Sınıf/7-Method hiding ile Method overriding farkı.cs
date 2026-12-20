/*
 * Hiding'de return type farklı olabilir

Parent:

public class Employee
{
    public int GetValue()
    {
        return 100;
    }
}

Child:

public class Manager : Employee
{
    public new string GetValue()
    {
        return "Manager";
    }
}

Bu mümkündür.

Yani:

Employee.GetValue() → int
Manager.GetValue()  → string
 * 
 * 
 * 
 * Overriding'de return type aynı olmalı

Parent:

public virtual int GetValue()
{
    return 100;
}

Child:

public override int GetValue()
{
    return 200;
}
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * */