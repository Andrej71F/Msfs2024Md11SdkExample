namespace Msfs2024Md11SdkExample;

public class MD11LeftMCDU
{
    private MD11EventSender sender;

    public MD11LeftMCDU(MD11EventSender sender)
    {
        this.sender = sender;
    }

    public void Press(MCDUButton btn)
    {
        sender.Press(MD11LeftMCDUButtons.Map[btn]);
    }
}