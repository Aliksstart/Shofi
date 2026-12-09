using System.IO;
using System.Text;

namespace Shofi.Links
{
    // MS-SHLLINK 2.3 — LinkInfo structure
    public class LinkInfo
    {
        private const int FlagHasVolumeIDAndLocalBasePath = 0x1;

        public string? LocalBasePath { get; }

        public LinkInfo(FileStream fs)
        {
            long sectionStart = fs.Position;

            byte[] buf4 = new byte[4];

            fs.Read(buf4, 0, 4);
            int linkInfoSize = BitConverter.ToInt32(buf4, 0);

            fs.Read(buf4, 0, 4); // LinkInfoHeaderSize — skip
            fs.Read(buf4, 0, 4);
            int linkInfoFlags = BitConverter.ToInt32(buf4, 0);

            fs.Read(buf4, 0, 4); // VolumeIDOffset — skip
            fs.Read(buf4, 0, 4);
            int localBasePathOffset = BitConverter.ToInt32(buf4, 0);

            if ((linkInfoFlags & FlagHasVolumeIDAndLocalBasePath) != 0)
            {
                long pathPos = sectionStart + localBasePathOffset;
                fs.Seek(pathPos, SeekOrigin.Begin);
                LocalBasePath = ReadNullTerminatedString(fs);
            }

            // Seek to end of LinkInfo section so the stream is ready for next section
            fs.Seek(sectionStart + linkInfoSize, SeekOrigin.Begin);
        }

        private static string ReadNullTerminatedString(FileStream fs)
        {
            var bytes = new List<byte>();
            int b;
            while ((b = fs.ReadByte()) > 0)
                bytes.Add((byte)b);
            return Encoding.Default.GetString(bytes.ToArray());
        }
    }
}
