interface A
{
    void MethodA();
}

interface B
{
    void MethodB();
}

class C : A, B  
{
    public void MethodA() { }
    public void MethodB() { }
}