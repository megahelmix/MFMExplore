using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MFMExplore
{
	internal class BootSectorInfo
	{
		internal const int DirectoryEntrySize = 32;
		internal BootSectorInfo() { }
		internal BootSectorInfo(byte[] sectorData)
		{
			OemId = Encoding.ASCII.GetString(sectorData, 0x03, 8).Trim();
			BytesPerSector = MFMParser.GetWordFromBytes(sectorData, 0x0B);
			SectorsPerCluster = sectorData[0x0D];
			ReservedSectors = MFMParser.GetWordFromBytes(sectorData, 0x0E);
			NumFATs = sectorData[0x10];
			MaxRootDirEntries = MFMParser.GetWordFromBytes(sectorData, 0x11);
			TotalSectorsShort = MFMParser.GetWordFromBytes(sectorData, 0x13);
			MediaDescriptor = sectorData[0x15];
			SectorsPerFAT = MFMParser.GetWordFromBytes(sectorData, 0x16);
			SectorsPerTrack = MFMParser.GetWordFromBytes(sectorData, 0x18);
			NumHeads = MFMParser.GetWordFromBytes(sectorData, 0x1A);
			HiddenSectors = MFMParser.GetDwordFromBytes(sectorData, 0x1C);
			TotalSectorsLong = MFMParser.GetDwordFromBytes(sectorData, 0x20);
			VolumeLabel = Encoding.ASCII.GetString(sectorData, 0x2B, 11).Trim();
			FsType = Encoding.ASCII.GetString(sectorData, 0x36, 8).Trim();
			BootSectorId = MFMParser.GetWordFromBytes(sectorData, 0x1FE);
		}
		string OemId { set; get; }
		internal UInt16 BytesPerSector { set; get; }
		internal byte SectorsPerCluster { set; get; }
		UInt16 ReservedSectors { set; get; }
		internal byte NumFATs { set; get; }
		internal UInt16 MaxRootDirEntries { set; get; }
		UInt16 TotalSectorsShort { set; get; }
		byte MediaDescriptor { set; get; }
		internal UInt16 SectorsPerFAT { set; get; }
		internal UInt16 SectorsPerTrack { set; get; }
		internal UInt16 NumHeads { set; get; }
		UInt32 HiddenSectors { set; get; }
		UInt32 TotalSectorsLong { set; get; }
		string VolumeLabel { set; get; }
		string FsType { set; get; }
		internal UInt16 BootSectorId { set; get; }
		internal int TotalSectors
		{
			get
			{
				return (TotalSectorsShort != 0) ? (int)TotalSectorsShort : (int)TotalSectorsLong;
			}
		}
		override public string ToString()
		{
			StringBuilder sb = new StringBuilder();
			sb.AppendLine($"OEM ID: {OemId}");
			sb.AppendLine($"Bytes/Sector: {BytesPerSector}");
			sb.AppendLine($"Sectors/Cluster: {SectorsPerCluster}");
			sb.AppendLine($"Reserved Sectors: {ReservedSectors}");
			sb.AppendLine($"Number of FATs: {NumFATs}");
			sb.AppendLine($"Max Root Dir Entries: {MaxRootDirEntries}");
			sb.AppendLine($"Total Sectors: {TotalSectors}");
			sb.AppendLine($"Media Descriptor: 0x{MediaDescriptor:X2}");
			sb.AppendLine($"Sectors/FAT: {SectorsPerFAT}");
			sb.AppendLine($"Sectors/Track: {SectorsPerTrack}");
			sb.AppendLine($"Number of Heads: {NumHeads}");
			sb.AppendLine($"Hidden Sectors: {HiddenSectors}");
			sb.AppendLine($"Volume Label: {VolumeLabel}");
			sb.AppendLine($"File System Type: {FsType}");
			return sb.ToString();
		}
		internal int FatStartSector
		{
			get
			{
				return (int)(ReservedSectors + HiddenSectors);
			}
		}
		internal int RootDirStartSector
		{
			get
			{
				return (int)(FatStartSector + (NumFATs * SectorsPerFAT));
			}
		}
		internal int RootDirSectors
		{
			get
			{
				return ((MaxRootDirEntries * DirectoryEntrySize) + (BytesPerSector - 1)) / BytesPerSector;
			}
		}
		internal int DataStartSector
		{
			get
			{
				return RootDirStartSector + RootDirSectors;
			}
		}

		internal int TotalClusters { get { return TotalSectors / SectorsPerCluster; } }
	}
}
