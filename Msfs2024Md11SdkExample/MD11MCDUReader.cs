using Microsoft.FlightSimulator.SimConnect;
using System;
using System.Runtime.InteropServices;

namespace Msfs2024Md11SdkExample;

public class MD11MCDUReader
{
    public const int ROWS = 14;
    public const int COLS = 24;
    public const int CHAR_COUNT = ROWS * COLS;

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct MCDUChar
    {
        public ushort Value;
        [MarshalAs(UnmanagedType.I1)] public bool Large;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct MCDUExportData
    {
        [MarshalAs(UnmanagedType.I1)] public bool Dspy;
        [MarshalAs(UnmanagedType.I1)] public bool Fail;
        [MarshalAs(UnmanagedType.I1)] public bool Msg;
        [MarshalAs(UnmanagedType.I1)] public bool Ofst;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = CHAR_COUNT)]
        public MCDUChar[] Text;
    }

    private SimConnect sim;

    public event Action<MCDUExportData>? OnUpdate;

    public MD11MCDUReader(SimConnect sim)
    {
        this.sim = sim;

        sim.OnRecvClientData += Sim_OnRecvClientData;

        int size = Marshal.SizeOf(typeof(MCDUChar)) * CHAR_COUNT + 4;

        sim.MapClientDataNameToID("MD11MCDU", 1);
        sim.AddToClientDataDefinition(1, 0, (uint)size);
        sim.RegisterStruct<MCDUExportData>(1);

        sim.RequestClientData(
            1, 1, 1,
            SIMCONNECT_CLIENT_DATA_PERIOD.SIM_FRAME,
            SIMCONNECT_CLIENT_DATA_REQUEST_FLAG.DEFAULT
        );
    }

    private void Sim_OnRecvClientData(SimConnect sender, SIMCONNECT_RECV_CLIENT_DATA data)
    {
        var mcdu = (MCDUExportData)data.Data;
        OnUpdate?.Invoke(mcdu);
    }
}