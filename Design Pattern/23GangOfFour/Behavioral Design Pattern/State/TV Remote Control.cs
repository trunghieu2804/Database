using Microsoft.Win32.SafeHandles;

namespace StateDesignPattern8;

///
/// Using the TV Remote Control, we can switch on and off the TV. 
/// That means the Remote control internally maintains two states (i.e., On and Off).
/// 

public interface IRemoteState
{
    void Switch(RemoteControl remote);
}

public class On : IRemoteState
{
    public void Switch(RemoteControl remote)
    {
        Console.WriteLine("Open TV");

        remote.SetState(new Off());
    }
}
public class Off : IRemoteState
{
    public void Switch(RemoteControl remote)
    {
        Console.WriteLine("Turn Off TV");

        remote.SetState(new On());
    }
}

public class RemoteControl
{
    private IRemoteState _currentState = new Off();

    public void SetState(IRemoteState state) => _currentState = state;

    public void Switch() => _currentState.Switch(this);
}

public class Program
{
    public static void Main1()
    {
        RemoteControl remote = new();

        remote.Switch(); // Turn On TV
        remote.Switch(); // Turn Off TV
        remote.Switch(); // Turn On TV
    }
}