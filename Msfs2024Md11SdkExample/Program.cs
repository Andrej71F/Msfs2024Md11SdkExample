using Microsoft.FlightSimulator.SimConnect;
using System;

//https://docs.flightsimulator.com/msfs2024/html/6_Programming_APIs/SimConnect/Programming_SimConnect_Clients_Using_Managed_Code.htm


namespace Msfs2024Md11SdkExample;

class Program
{
    static SimConnect sim;

    static void Main()
    {
        sim = new SimConnect("MD11", IntPtr.Zero, 0x0402, null, 0);

        var sender = new MD11EventSender(sim);
        var mcdu = new MD11LeftMCDU(sender);

        var reader = new MD11MCDUReader(sim);
        reader.OnUpdate += data =>
        {
            Console.Clear();
            Console.WriteLine($"DSPY:{data.Dspy} FAIL:{data.Fail} MSG:{data.Msg} OFST:{data.Ofst}");

            for (int r = 0; r < MD11MCDUReader.ROWS; r++)
            {
                string line = "";
                for (int c = 0; c < MD11MCDUReader.COLS; c++)
                {
                    var ch = data.Text[r * MD11MCDUReader.COLS + c];
                    line += char.ConvertFromUtf32(ch.Value);
                }

                Console.WriteLine(line);
            }
        };

        Console.WriteLine("Press ENTER to send LSK1L");
        Console.ReadLine();

        mcdu.Press(MCDUButton.LSK1L);
    }
}