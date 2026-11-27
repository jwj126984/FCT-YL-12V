using System;
using Common.UDS;

public static class VoyahClearResponseSmoke
{
    static void Check(bool value, string name) { if (!value) throw new Exception(name); }
    public static int Main()
    {
        byte[] ah = { 0x71, 0x01, 0x64, 0x81, 0x00 };
        byte[] dtc = { 0x54 };
        Check(PlayUDSHelper.VoyahClearResponseMatches(new byte[] { 5, 0x71, 1, 0x64, 0x81, 0, 0xCC, 0xCC }, ah), "AH positive");
        Check(PlayUDSHelper.VoyahClearResponseMatches(new byte[] { 1, 0x54, 0xCC, 0xCC, 0xCC, 0xCC, 0xCC, 0xCC }, dtc), "DTC positive");
        Check(!PlayUDSHelper.VoyahClearResponseMatches(new byte[] { 3, 0x7F, 0x31, 0x22 }, ah), "negative response");
        Check(!PlayUDSHelper.VoyahClearResponseMatches(new byte[] { 5, 0x71, 1, 0x64, 0x81, 1 }, ah), "routine result failure");
        Check(!PlayUDSHelper.VoyahClearResponseMatches(new byte[] { 5, 0x71, 1 }, ah), "truncated response");
        Check(!PlayUDSHelper.VoyahClearResponseMatches(new byte[] { 2, 0x54, 0 }, dtc), "unexpected length");
        Check(!PlayUDSHelper.VoyahClearResponseMatches(null, dtc), "missing response");
        Console.WriteLine("PASS: customer responses, negative, wrong result, length and missing data");
        return 0;
    }
}
