using System.Diagnostics;

namespace Shofi
{
    // TODO: alias launch is not defined yet.
    // youtube.com = chrome.exe https://youtube.com
    // ed youtube = edge.exe https://youtube.com
    // grok = edge.exe https://grok.com
    // ps grok <path> = open PowerShell, cd to <path>, run grok
    public class AliasExecutable : Executable
    {
        public AliasExecutable(string name)
            : base(name)
        {
        }

        public override ProcessStartInfo CreateStartInfo()
        {
            throw new NotSupportedException("Alias launch is not implemented.");
        }
    }
}
