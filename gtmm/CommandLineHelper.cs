using System;
using System.Collections.Generic;
using System.Text;

namespace gtmm;
internal static class CommandLineHelper
{
    public static bool DebugPretendInstalled { get; set; } = false;
    public static List<Models.ModItem> DebugFakeMods { get; set; } = [];
}
