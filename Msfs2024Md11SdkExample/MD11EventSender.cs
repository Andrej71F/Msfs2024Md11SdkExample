using Microsoft.FlightSimulator.SimConnect;

namespace Msfs2024Md11SdkExample;

public class MD11EventSender
{
    private SimConnect sim;

    public MD11EventSender(SimConnect sim)
    {
        this.sim = sim;
    }

    public void Press(int eventId)
    {
        sim.SetLVar("L:CEVENT", eventId);
    }
}