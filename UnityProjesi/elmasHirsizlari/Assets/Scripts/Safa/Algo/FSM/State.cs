// Kaynak: ders, 7. hafta
public abstract class State<T>
{
    public virtual string Name => GetType().Name;

    public virtual void Enter(T owner) { }
    public abstract void Execute(T owner);
    public virtual void Exit(T owner) { }
}
