using System.IO;
using System.Text;

namespace Shofi.Links
{
    public class Lnk
    {
        private const int FlagHasLinkTargetIDList = 0x1;
        private const int FlagHasLinkInfo         = 0x2;
        private const int FlagHasName             = 0x4;
        private const int FlagHasRelativePath     = 0x8;
        private const int FlagHasWorkingDir       = 0x10;
        private const int FlagHasArguments        = 0x20;
        private const int FlagHasIconLocation     = 0x40;
        private const int FlagIsUnicode           = 0x80;

        public string? TargetPath { get; private set; }
        public string? Arguments  { get; private set; }
        public string? WorkingDirectory { get; private set; }
        public string? IconLocation { get; private set; }
        public int IconIndex { get; private set; }
        public string  DisplayName { get; private set; }

        public Lnk(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException(path);

            if (!path.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase))
                throw new FileFormatException();

            // Display name defaults to filename without extension
            DisplayName = Path.GetFileNameWithoutExtension(path);

            using (FileStream fs = File.OpenRead(path))
            {
                Header header = new Header(fs);
                if (!header.IsHeaderSize)
                    throw new FileFormatException();
                if (!header.IsLinkCLSID)
                    throw new FileFormatException();

                bool isUnicode = (header.LinkFlags & FlagIsUnicode) != 0;
                IconIndex = header.IconIndex;

                // Skip LinkTargetIDList if present (MS-SHLLINK 2.2)
                if ((header.LinkFlags & FlagHasLinkTargetIDList) != 0)
                {
                    byte[] idListSizeBuf = new byte[2];
                    fs.Read(idListSizeBuf, 0, 2);
                    ushort idListSize = BitConverter.ToUInt16(idListSizeBuf, 0);
                    fs.Seek(idListSize, SeekOrigin.Current);
                }

                // Read LinkInfo if present (MS-SHLLINK 2.3)
                if ((header.LinkFlags & FlagHasLinkInfo) != 0)
                {
                    LinkInfo linkInfo = new LinkInfo(fs);
                    TargetPath = linkInfo.LocalBasePath;
                }

                // Read StringData sections (MS-SHLLINK 2.4)
                // Each present string: UInt16 CountCharacters + data (Unicode or ANSI)
                if ((header.LinkFlags & FlagHasName) != 0)
                    ReadStringData(fs, isUnicode); // NAME_STRING — skip, we use filename

                if ((header.LinkFlags & FlagHasRelativePath) != 0)
                    ReadStringData(fs, isUnicode); // RELATIVE_PATH — skip

                if ((header.LinkFlags & FlagHasWorkingDir) != 0)
                    WorkingDirectory = ReadStringData(fs, isUnicode);

                if ((header.LinkFlags & FlagHasArguments) != 0)
                    Arguments = ReadStringData(fs, isUnicode);

                if ((header.LinkFlags & FlagHasIconLocation) != 0)
                    IconLocation = ReadStringData(fs, isUnicode);
            }
        }

        private static string ReadStringData(FileStream fs, bool isUnicode)
        {
            byte[] countBuf = new byte[2];
            fs.Read(countBuf, 0, 2);
            int charCount = BitConverter.ToUInt16(countBuf, 0);
            int byteCount = isUnicode ? charCount * 2 : charCount;
            byte[] data = new byte[byteCount];
            fs.Read(data, 0, byteCount);
            return isUnicode
                ? Encoding.Unicode.GetString(data)
                : Encoding.Default.GetString(data);
        }
    }
}
