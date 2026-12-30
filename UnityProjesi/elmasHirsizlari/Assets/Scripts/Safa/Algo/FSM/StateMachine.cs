// Kaynak: ders, 7. hafta
public class StateMachine<T>
{
    readonly T owner;

    public State<T> Current { get; private set; }
    public State<T> Previous { get; private set; }
    public State<T> Global { get; set; }

    public StateMachine(T owner)
    {
        this.owner = owner;
    }

    public void Update()
    {
        // ÇALIŞ: global ve mevcut durumun çalışma sırası
        Global?.Execute(owner);
        Current?.Execute(owner);
    }

    public void ChangeState(State<T> next)
    {
        if (next == null || next == Current) return;
        Previous = Current;
        // ÇALIŞ: durum geçişi (Exit, Enter)
        Current?.Exit(owner);
        Current = next;
        Current.Enter(owner);
    }

    public void RevertToPreviousState()
    {
        ChangeState(Previous);
    }

    public bool IsIn(State<T> state)
    {
        return Current == state;
    }
}
