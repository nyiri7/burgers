namespace Burgers.Domain.Orders;

public abstract class OrderState
{
    public abstract string Name { get; }

    public virtual void Next(Order order) =>
        throw new InvalidOperationException($"An order in '{Name}' state cannot move on.");

    public virtual void Cancel(Order order) =>
        throw new InvalidOperationException($"An order in '{Name}' state cannot be cancelled.");

    public override string ToString() => Name;
}

public class NewState : OrderState
{
    public override string Name => "New";
    public override void Next(Order order) => order.State = new InProgressState();
    public override void Cancel(Order order) => order.State = new CancelledState();
}

public class InProgressState : OrderState
{
    public override string Name => "In progress";
    public override void Next(Order order) => order.State = new DoneState();
}

public class DoneState : OrderState
{
    public override string Name => "Done";
    public override void Next(Order order) => order.State = new CompletedState();
}

public class CompletedState : OrderState
{
    public override string Name => "Completed";
}

public class CancelledState : OrderState
{
    public override string Name => "Cancelled";
}
