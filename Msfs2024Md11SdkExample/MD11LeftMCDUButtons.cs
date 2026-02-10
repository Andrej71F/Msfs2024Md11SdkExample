namespace Msfs2024Md11SdkExample;

public enum MCDUButton
{
    LSK1L, LSK1R,
    LSK2L, LSK2R,
    LSK3L, LSK3R,
    LSK4L, LSK4R,
    LSK5L, LSK5R,
    LSK6L, LSK6R,

    DIR,
    NAV_RAD,
    PERF,
    INIT,
    TO_APPR,
    FPLN,
    PROG,
    FIX,
    SEC_FPLN,
    REF,
    ENG_OUT,
    MENU,

    UP,
    DOWN,
    NEXT,

    NUM0, NUM1, NUM2, NUM3, NUM4, NUM5, NUM6, NUM7, NUM8, NUM9,

    DOT,
    SLASH,
    PLUS,
    MINUS,
    CLR
}

public static class MD11LeftMCDUButtons
{
    public static readonly Dictionary<MCDUButton, int> Map = new()
    {
        { MCDUButton.LSK1L, 70019 },
        { MCDUButton.LSK1R, 70021 },
        { MCDUButton.LSK2L, 70023 },
        { MCDUButton.LSK2R, 70025 },
        { MCDUButton.LSK3L, 70027 },
        { MCDUButton.LSK3R, 70029 },
        { MCDUButton.LSK4L, 70031 },
        { MCDUButton.LSK4R, 70033 },
        { MCDUButton.LSK5L, 70035 },
        { MCDUButton.LSK5R, 70037 },
        { MCDUButton.LSK6L, 70039 },
        { MCDUButton.LSK6R, 70041 },

        { MCDUButton.DIR, 69989 },
        { MCDUButton.NAV_RAD, 69991 },
        { MCDUButton.PERF, 69993 },
        { MCDUButton.INIT, 69995 },
        { MCDUButton.TO_APPR, 69997 },
        { MCDUButton.FPLN, 69999 },
        { MCDUButton.PROG, 70001 },
        { MCDUButton.FIX, 70003 },
        { MCDUButton.SEC_FPLN, 70005 },
        { MCDUButton.REF, 70007 },
        { MCDUButton.ENG_OUT, 70009 },
        { MCDUButton.MENU, 70011 },

        { MCDUButton.UP, 70013 },
        { MCDUButton.NEXT, 70015 },
        { MCDUButton.DOWN, 70017 },

        { MCDUButton.NUM1, 69965 },
        { MCDUButton.NUM2, 69967 },
        { MCDUButton.NUM3, 69969 },
        { MCDUButton.NUM4, 69971 },
        { MCDUButton.NUM5, 69973 },
        { MCDUButton.NUM6, 69975 },
        { MCDUButton.NUM7, 69977 },
        { MCDUButton.NUM8, 69979 },
        { MCDUButton.NUM9, 69981 },
        { MCDUButton.NUM0, 69985 },

        { MCDUButton.DOT, 69983 },
        { MCDUButton.SLASH, 69987 },
        { MCDUButton.PLUS, 69959 },
        { MCDUButton.MINUS, 69957 },
        { MCDUButton.CLR, 69963 }
    };
}
