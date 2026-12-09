namespace Shofi.Links
{
    public struct Header
    {
        Int32 _headerSize; // 4 bytes
        public bool IsHeaderSize {
            get {
                return _headerSize == 0x4C;
            }
        }
        Guid _linkCLSID; // 16 bytes
        public bool IsLinkCLSID {
            get
            {
                Guid guid = new Guid("00021401-0000-0000-C000-000000000046");
                return _linkCLSID.Equals(guid);
            }
        }
        Int32 _linkFlags; // 4 bytes
        public Int32 LinkFlags { get { return _linkFlags; } }
        Int32 _fileAttributes; // 4 bytes
        DateTime _creationTime; // 8 Bytes
        DateTime _acessTIme; // 8 Bytes
        DateTime _writeTime; // 8 Bytes
        Int32 _fileSize; // 4 bytes
        public Int32 IconIndex { get; private set; } // 4 bytes
        Int32 _showCommand; // = new byte[4];
        short _hotKeys; // = new byte[2];
        byte[] _reserved = new byte[10];
        // Reversed1
        // Reversed2
        // Reversed3
        public Header(FileStream fs) {
            //byte[] data = new byte[76];
            byte[] headerSize = new byte[4];
            fs.Read(headerSize, 0, headerSize.Length);
            _headerSize = BitConverter.ToInt32(headerSize, 0);
            byte[] CLSID = new byte[16];
            fs.Read(CLSID, 0, CLSID.Length);
            _linkCLSID = new Guid(CLSID);
            byte[] linkFlags = new byte[4];
            fs.Read(linkFlags, 0, linkFlags.Length);
            _linkFlags = BitConverter.ToInt32(linkFlags, 0);
            byte[] fileAttributes = new byte[4];
            fs.Read(fileAttributes, 0, fileAttributes.Length);
            _fileAttributes = BitConverter.ToInt32(fileAttributes, 0);
            byte[] creationTime = new byte[8];
            fs.Read(creationTime, 0, creationTime.Length);
            _creationTime = DateTime.FromFileTimeUtc(BitConverter.ToInt64(creationTime, 0));
            byte[] accessTime = new byte[8];
            fs.Read(accessTime, 0, accessTime.Length);
            byte[] writeTime = new byte[8];
            fs.Read(writeTime, 0, writeTime.Length);
            _acessTIme = DateTime.FromFileTimeUtc(BitConverter.ToInt64(accessTime, 0));
            _writeTime = DateTime.FromFileTimeUtc(BitConverter.ToInt64(writeTime, 0));
            byte[] fileSize = new byte[4];
            fs.Read(fileSize, 0, fileSize.Length);
            _fileSize = BitConverter.ToInt32(fileSize, 0);
            byte[] iconIndex = new byte[4];
            fs.Read(iconIndex, 0, iconIndex.Length);
            IconIndex = BitConverter.ToInt32(iconIndex, 0);
            byte[] showCommand = new byte[4];
            fs.Read(showCommand, 0, showCommand.Length);
            _showCommand = BitConverter.ToInt32(showCommand, 0);
            byte[] hotKeys = new byte[2];
            fs.Read(hotKeys, 0, hotKeys.Length);
            _hotKeys = BitConverter.ToInt16(hotKeys, 0);
            fs.Read(_reserved, 0, _reserved.Length);
        }
    }
}
