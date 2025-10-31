using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MFMExplore
{
	internal class MbrPartitionTable
	{
		public MbrPartitionTable() { }
		private const int PartitionEntrySize = 16;
		internal List<MbrPartitionEntry> PartitionEntries { set; get; } = new List<MbrPartitionEntry>();
		internal MbrPartitionTable(byte[] sectorData)
		{
			if (sectorData.Length != MFMParser.sectorSize)
			{
				throw new ArgumentException($"Sector data must be exactly {MFMParser.sectorSize} bytes.");
			}
			for (int i = 0; i < 4; i++)
			{
				byte[] entryData = new byte[PartitionEntrySize];
				Array.Copy(sectorData, 0x1BE + (i * PartitionEntrySize), entryData, 0, PartitionEntrySize);
				MbrPartitionEntry partitionEntry = new MbrPartitionEntry(entryData);
				if (!partitionEntry.IsEmpty)
				{
					PartitionEntries.Add(partitionEntry);
				}
			}
		}
	}

	internal class MbrPartitionEntry
	{
		public MbrPartitionEntry() { }
		internal MbrPartitionEntry(byte[] entryData)
		{
			BootIndicator = entryData[0];
			StartHead = entryData[1];
			StartSector = (byte)(entryData[2] & 0x3F);
			StartCylinder = (ushort)(((entryData[2] & 0xC0) << 2) | entryData[3]);
			PartitionType = entryData[4];
			EndHead = entryData[5];
			EndSector = (byte)(entryData[6] & 0x3F);
			EndCylinder = (ushort)(((entryData[6] & 0xC0) << 2) | entryData[7]);
			StartingLBA = BitConverter.ToUInt32(entryData, 8);
			TotalSectors = BitConverter.ToUInt32(entryData, 12);
		}
		internal byte BootIndicator { set; get; }
		internal byte StartHead { set; get; }
		internal byte StartSector { set; get; }
		internal ushort StartCylinder { set; get; }
		internal byte PartitionType { set; get; }
		internal byte EndHead { set; get; }
		internal byte EndSector { set; get; }
		internal ushort EndCylinder { set; get; }
		internal UInt32 StartingLBA { set; get; }
		internal UInt32 TotalSectors { set; get; }
		internal bool IsBootable => BootIndicator == 0x80;
		internal bool IsEmpty => PartitionType == 0x00;
		public override string ToString()
		{
			return $"c/h/s = {StartCylinder}/{StartHead}/{StartSector}, type {PartitionType}, {TotalSectors} sectors";
		}
	}
}
