using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MFMExplore
{
	internal class DosFileInfo
	{
		internal DosFileInfo() { }
		internal DosFileInfo(List<byte> dirData, int entry)
		{
			EntryNumber = entry;
			int entryOffset = entry * BootSectorInfo.DirectoryEntrySize;
			if(dirData.Count < entryOffset + BootSectorInfo.DirectoryEntrySize)
			{
				// not enough data
				return;
			}
			if (dirData[entryOffset] != 0x00)
			{
				if (dirData[entryOffset] == 0xE5)
				{
					// deleted entry
					IsDeleted = true;
				}
				fileName = Encoding.ASCII.GetString(dirData.ToArray(), entryOffset, 8).Trim();
				fileExt = Encoding.ASCII.GetString(dirData.ToArray(), entryOffset + 8, 3).Trim();
				fileAttr = dirData[entryOffset + 0x0B];
				lastModTime = MFMParser.GetWordFromBytes(dirData.ToArray(), entryOffset + 0x16);
				lastModDate = MFMParser.GetWordFromBytes(dirData.ToArray(), entryOffset + 0x18);
				StartCluster = MFMParser.GetWordFromBytes(dirData.ToArray(), entryOffset + 0x1A);
				FileSize = MFMParser.GetDwordFromBytes(dirData.ToArray(), entryOffset + 0x1C);
			}
		}
		int EntryNumber { set; get; }
		internal bool isValid { get { return !string.IsNullOrEmpty(fileName); } }
		string fileName { set; get; }
		string fileExt { set; get; }
		byte fileAttr { set; get; }
		bool isReadOnly { get { return (fileAttr & 0x01) != 0; } }
		bool isHidden { get { return (fileAttr & 0x02) != 0; } }
		bool isSystem { get { return (fileAttr & 0x04) != 0; } }
		internal bool IsVolumeId { get { return (fileAttr & 0x08) != 0; } }
		internal bool IsDirectory { get { return (fileAttr & 0x10) != 0; } }
		bool isArchive { get { return (fileAttr & 0x20) != 0; } }
		internal bool IsDeleted { set; get; } = false;
		internal string FullName { get { return fileName + (string.IsNullOrEmpty(fileExt) ? "" : (IsVolumeId ? "" : ".") + fileExt); }
			set
			{ 
				if(!IsVolumeId)
				{
					string[] parts = value.Split(new char[] { '.' }, 2);
					fileName = parts[0];
					if(parts.Length > 1)
					{
						fileExt = parts[1];
					}
					else
					{
						fileExt = "";
					}
				}
			}
		}
		UInt16 lastModTime { set; get; }
		UInt16 lastModDate { set; get; }
		internal UInt16 StartCluster { set; get; }
		internal UInt32 FileSize { set; get; }
		bool showFileSize { get { return !IsDirectory && !IsVolumeId; } }
		internal DateTime lastModDatim { get { return MFMParser.ParseFATDateTime(lastModDate, lastModTime); } }
		public override string ToString()
		{
			return $"{lastModDatim.ToString()} {(isReadOnly ? "R" : "")}{(isHidden ? "H" : "")}{(isSystem ? "S" : "")}{(IsDirectory ? "<DIR>" : "")}{(isArchive ? "A" : "")}{(IsVolumeId ? "V" : "")} {(showFileSize ? FileSize.ToString() : "")} {FullName}";
		}
	}
}
