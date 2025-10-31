using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/*
 Digital Binary Format (Version 0)
File structure (starting with the shared header above)

byte[8] identifier;		8
int32 version;				4
int32 type;					4
uint32 initial_state;	4
double begin_time;		8
double end_time;			8
uint64 num_transitions;	8
for each transition in num_transitions
    double transition_time;	8
*/
namespace MFMExplore
{
	internal class MFMParser
	{
		const int initial_state_offset = 16;
		const int begin_time_offset = 20;
		const int num_transitions_offset = 36;
		const int num_transitions_list_offset = num_transitions_offset + 8;
		const string cStr4EPattern = "333223"; // MFM encoding of 0x4E byte
		const char errorChar = 'E';
		internal const int sectorSize = 512;

		enum LastEdge
		{
			Unknown,
			Clock,
			Data
		};
		static LastEdge lastEdge = LastEdge.Unknown;

		enum FieldType
		{
			Unknown = 0,
			AddressField,
			DataField,
		};
		static FieldType currentFieldType = FieldType.Unknown;

		static int bitCount;
		static byte currentByte;
		static List<byte> mfmBytes;
		static bool mfmViolation = false;
		static bool syncByte = false;
		static int dataByteCount = 0;
		static bool forceResync = false;

		public static void MFMParse(string indexBinaryFile, string mfmDataBinaryFile)
		{
			string cachePath = Properties.Settings.Default.CacheDir;
			if (!Directory.Exists(cachePath))
			{
				Directory.CreateDirectory(cachePath);
			}
			byte[] indexData = File.ReadAllBytes(indexBinaryFile);
			int indexState = (int)BitConverter.ToUInt32(indexData, initial_state_offset);
			List<double> indexTransitions = new List<double>();
			int offset = num_transitions_list_offset;
			int cyl = 0, head = 0, sector = 0;
			bool isDefect = false;
			while (offset < indexData.Length)
			{
				if (indexState == 1)
				{
					double transitionTime = BitConverter.ToDouble(indexData, offset);
					indexTransitions.Add(transitionTime);

					if (indexTransitions.Count > 15)
					{
						break;
					}
				}
				offset += 8;
				indexState ^= 1; // toggle state
			}

			byte[] binData = File.ReadAllBytes(mfmDataBinaryFile);
			ulong numTransitions = BitConverter.ToUInt64(binData, num_transitions_offset);
			Console.WriteLine($"Number of transitions: {numTransitions}");
			double lastTransitionTime = BitConverter.ToDouble(binData, begin_time_offset);
			offset = num_transitions_list_offset;
			List<char> mfmBits = null;
			List<List<char>> mfmBitBlocks = new List<List<char>>();
			for (int blockIdx = 0; blockIdx < indexTransitions.Count - 1; blockIdx++)
			{
				double blockStart = indexTransitions[blockIdx];
				double blockEnd = indexTransitions[blockIdx + 1];

				List<double> transitions = new List<double>();
				while ((offset < binData.Length) && (lastTransitionTime < blockStart))
				{
					// skip transitions before block start
					lastTransitionTime = BitConverter.ToDouble(binData, offset);
					offset += 8;
				}
				while ((offset < binData.Length) && (lastTransitionTime <= blockEnd))
				{
					double transitionTime = BitConverter.ToDouble(binData, offset);
					double delta = (transitionTime - lastTransitionTime) * 1000000000;
					transitions.Add(delta);
					offset += 8;
					lastTransitionTime = transitionTime;
				}

				List<char> mfmBitsTmp = new List<char>();
				foreach (double delta in transitions)
				{
					if (delta >= 139)
					{
						if (delta < 240)
						{
							mfmBitsTmp.Add('2');
							continue;
						}
						if (delta >= 261)
						{
							if (delta < 340)
							{
								mfmBitsTmp.Add('3');
								continue;
							}
							if (delta >= 361)
							{
								if (delta < 460)
								{
									mfmBitsTmp.Add('4');
									continue;
								}
							}
						}
					}
					mfmBitsTmp.Add(errorChar);
				}
				// trim leading errors
				int idxLastStartErr = mfmBitsTmp.Take(15).ToString().LastIndexOfAny(new char[] { errorChar, '4' });
				if (idxLastStartErr >= 0)
				{
					mfmBitsTmp = mfmBitsTmp.Skip(idxLastStartErr + 1).ToList();
				}
				File.WriteAllLines($@"d:\work\bits_{blockIdx.ToString("0###")}.txt", mfmBitsTmp.Select(x => x.ToString()));
				mfmBitBlocks.Add(mfmBitsTmp);
			}
			// filter out too short blocks
			int maxLen = mfmBitBlocks.Max(x => x.Count);
			int tolerance = maxLen / 1000; // 1%% tolerance
			mfmBitBlocks = mfmBitBlocks.Where(x => x.Count >= (maxLen - tolerance)).ToList();

			// Now merge the bit blocks
			for (int blockIdx = 0; blockIdx < mfmBitBlocks.Count; blockIdx++)
			{
				List<char> mfmBitsTmp = mfmBitBlocks[blockIdx];
				if (mfmBits == null)
				{
					mfmBits = mfmBitsTmp;
				}
				else
				{
					mfmBits = MergeBitLists(mfmBits, mfmBitsTmp, blockIdx);
					File.WriteAllLines($@"d:\work\mergebits_{blockIdx.ToString("0###")}.txt", mfmBits.Select(x => x.ToString()));
				}
			}
			string mfmBitString = new string(mfmBits.ToArray());

			// Now decode MFM bits to bytes
			// Sync to 4E pattern
			int idx = 0;
			int chunkCount = 0;
			while (idx < mfmBits.Count)
			{
				lastEdge = LastEdge.Unknown;
				bitCount = 0;
				currentByte = 0;
				mfmBytes = new List<byte>();
				mfmViolation = false;
				int startIdx = -1;
				int syncCount = 0;
				while ((idx >= 0) && (syncCount < 80))
				{
					startIdx = -1;
					if (currentFieldType == FieldType.AddressField)
					{
						currentFieldType = FieldType.Unknown;
						// search directly for sync pattern if we are in address field
						int syncIdx = mfmBitString.IndexOf(new string('2', 80), idx);
						if ((syncIdx > 0) && ((syncIdx - idx) < 100))
						{
							syncCount = 80;
							startIdx = idx = syncIdx;
							syncByte = true;  // next 1-bit must start a new byte (0xA1) should follow
							break;
						}
					}
					idx = mfmBitString.IndexOf(cStr4EPattern, idx);
					if (idx >= 0)
					{
						startIdx = idx;
						int count = 1;
						idx += cStr4EPattern.Length;
						while ((idx < mfmBitString.Length) && (mfmBitString.IndexOf(cStr4EPattern, idx) == idx))
						{
							count++;
							idx += cStr4EPattern.Length;
						}
						// check for following sync patterns
						syncCount = 0;
						while ((idx < mfmBitString.Length) && (mfmBitString[idx] == '2'))
						{
							syncCount++;
							idx += 1;
						}
						if (syncCount > 80)
						{
							Console.WriteLine($"Found {count} 0x4E patterns at index {startIdx} with {syncCount} 2s");
						}
					}
				}

				if (startIdx < 0)
				{
					Console.WriteLine("No more sync pattern found");
					return;
				}

				idx = startIdx;
				lastEdge = LastEdge.Clock;
				while ((idx < mfmBits.Count) && (mfmBits[idx] != errorChar))
				{
					char bit = mfmBits[idx++];
					if (bit == '2')
					{
						AddBit((lastEdge == LastEdge.Clock) ? 0 : 1);
					}
					else if (bit == '3')
					{
						AddBit(0);
						if (lastEdge == LastEdge.Clock)
						{
							AddBit(1);
							lastEdge = LastEdge.Data;
						}
						else
						{
							//AddBit(0);
							lastEdge = LastEdge.Clock;
						}
					}
					else if (bit == '4')
					{
						AddBit(0);
						AddBit((lastEdge == LastEdge.Clock) ? 0 : 1);
						if (lastEdge == LastEdge.Clock)
						{
							Console.WriteLine($"MFM-violation at idx {idx}");
							mfmViolation = true;
						}
					}
					if (forceResync)
					{
						forceResync = false;
						if (currentFieldType == FieldType.DataField)
						{
							currentFieldType = FieldType.Unknown;
						}
						break;
					}
				}
				chunkCount++;
				File.WriteAllBytes(Path.Combine(cachePath, $@"mfm_bytes_{chunkCount.ToString("0##")}.bin"), mfmBytes.ToArray());

				// validate CRC if possible
				if ((currentFieldType == FieldType.AddressField))
				{
					int strt = mfmBytes.IndexOf(0xA1);
					int dataLen = 5;
					if ((strt >= 0) && (mfmBytes.Count > (strt + dataLen + 2)))
					{
						ushort crcInData = (ushort)((mfmBytes[dataLen + strt] << 8) | mfmBytes[dataLen + strt + 1]);
						CRCChecker.DoCRCCheck(Properties.Settings.Default.CRCparamsAddress, mfmBytes.Skip(strt).Take(dataLen).ToArray(), crcInData);
						cyl = (int)(mfmBytes[strt + 2] | (((mfmBytes[strt + 1] & 0x03) ^ 0x02) << 8));
						head = (int)(mfmBytes[strt + 3] & 0x1F);
						sector = (int)(mfmBytes[strt + 4]);
						isDefect = (mfmBytes[strt + 3] & 0x80) != 0;
					}
				}
				else if (mfmBytes.Count > (sectorSize + 12))
				{
					int strt = mfmBytes.IndexOf(0xA1);
					int dataLen = sectorSize + 2;
					if ((strt >= 0) && (mfmBytes.Count > (strt + dataLen + 2)))
					{
						UInt32 crcInData = (UInt32)((mfmBytes[dataLen + strt] << 24) | (mfmBytes[dataLen + strt + 1] << 16) | (mfmBytes[dataLen + strt + 2] << 8) | mfmBytes[dataLen + strt + 3]);
						bool crcErr = CRCChecker.DoCRCCheck(Properties.Settings.Default.CRCparamsSector, mfmBytes.Skip(strt).Take(dataLen).ToArray(), crcInData);
						string cylPath = GetCylinderCachePath(cyl);
						if (!Directory.Exists(cylPath))
						{
							Directory.CreateDirectory(cylPath);
						}
						File.WriteAllBytes(Path.Combine(cylPath, GetSectorCacheFileName(head, sector, isDefect, crcErr)), mfmBytes.Skip(strt + 2).Take(sectorSize).ToArray());
					}
				}
			}

			Console.WriteLine("Done");
		}

		internal static string GetCylinderCachePath(int cyl)
		{
			return Path.Combine(Properties.Settings.Default.CacheDir, $"cyl_{cyl.ToString("0###")}");
		}

		internal static string GetSectorCacheFileName(int head, int sector, bool isDefect = false, bool crcErr = false)
		{
			return $@"sector_{head}-{sector.ToString("0#")}{(isDefect ? "-defect" : "")}{(crcErr ? "-CRCERR" : "")}.bin";
		}

		static void AddBit(int bit)
		{
			if (syncByte && (bit == 1))
			{
				syncByte = false;
				if (bitCount > 0)
				{
					mfmBytes.Add(currentByte);
					bitCount = 0;
					currentByte = 0;
				}
			}
			currentByte = (byte)((currentByte << 1) | (bit & 1));
			bitCount++;
			if (bitCount == 8)
			{
				if (mfmViolation)
				{
					if (mfmBytes.Last() == 0xA1)
					{
						currentFieldType = ((currentByte & 0xFC) == 0xFC) ? FieldType.AddressField :
							((currentByte == 0xFB) || (currentByte == 0xF8)) ? FieldType.DataField :
							FieldType.Unknown;
						dataByteCount = 0;
						mfmViolation = false;
					}
					else if (currentByte != 0xA1)
					{
						currentFieldType = FieldType.Unknown;
						mfmViolation = false;
					}
				}
				mfmBytes.Add(currentByte);
				dataByteCount++;
				if (((currentFieldType == FieldType.DataField) && (dataByteCount > 518)) ||
					((currentFieldType == FieldType.AddressField) && (dataByteCount > 7)))
				{
					forceResync = true;
				}
				bitCount = 0;
				currentByte = 0;
			}
		}

		static List<char> MergeBitLists(List<char> list1, List<char> list2, int blockIdx)
		{
			int i1 = 0, i2 = 0;
			bool bFirst = true;
			while ((i1 < list1.Count) && (i2 < list2.Count))
			{
				while ((i1 < list1.Count) && (i2 < list2.Count) && ((list1[i1] == list2[i2]) || (list2[i2] == errorChar)))
				{
					i1++;
					i2++;
				}
				if ((i1 >= list1.Count) || (i2 >= list2.Count))
				{
					break;
				}
				int idiff1 = i1, idiff2 = i2;

				bool resynced = false;
				if (bFirst)
				{
					bool mod1 = list1.Count > list2.Count;
					int lenDiff = mod1 ? list1.Count - list2.Count : list2.Count - list1.Count;
					for (int off = 1; off <= lenDiff; off++)
					{
						if (mod1)
						{
							if (IsInSync(list1, list2, idiff1 + off, idiff2))
							{
								idiff1 += off;
								resynced = true;
								break;
							}
						}
						else
						{
							if (IsInSync(list1, list2, idiff1, idiff2 + off))
							{
								idiff2 += off;
								resynced = true;
								break;
							}
						}
					}

					bFirst = false;
				}
				if (!resynced)
				{
					for (int disp = 1; disp < 10; disp++)
					{
						if (IsInSync(list1, list2, idiff1 + disp, idiff2 + disp))
						{
							idiff2 += disp;
							idiff1 += disp;
							resynced = true;
							break;
						}
					}
				}
				if (!resynced)
				{
					for (int disp = 0; disp < 10; disp++)
					{
						int off = 0;
						while (off < 10)
						{
							off++;
							if (IsInSync(list1, list2, idiff1, idiff2 + off))
							{
								idiff2 += off;
								break;
							}
							if (IsInSync(list1, list2, idiff1 + off, idiff2))
							{
								idiff1 += off;
								break;
							}
						}
						if (off < 10)
						{
							resynced = true;
							break;
						}
						idiff2++;
						idiff1++;
					}
				}
				if (resynced)
				{
					while ((i1 < idiff1) || (i2 < idiff2))
					{
						if ((list1[i1] == errorChar) ||
							((i1 > 0) && (list1[i1 - 1] == errorChar) && (list2[i2] != errorChar) && (i2 > 0) && (list2[i2 - 1] != errorChar)))
						{
							list1[i1] = list2[i2];
						}
						if (i1 < idiff1)
							i1++;
						if (i2 < idiff2)
							i2++;
					}
				}
				else
				{
					Console.WriteLine($"{blockIdx}: Could not resync at idx1={i1}, idx2={i2}");
					break; // give up
				}
			}

			return list1;
		}

		static bool IsInSync(List<char> list1, List<char> list2, int idx1, int idx2)
		{
			int cnt = 0, errCnt = 0, seqLen = 10;
			while ((idx1 < list1.Count) && (idx2 < list2.Count) &&
				((list1[idx1] == list2[idx2]) ||
				(list1[idx1] == errorChar) || (list2[idx2] == errorChar) ||
				((idx1 > 0) && (list1[idx1 - 1] == errorChar)) || ((idx2 > 0) && (list2[idx2 - 1] == errorChar))) &&
				(cnt < seqLen))
			{
				if (list1[idx1] != list2[idx2])
				{
					errCnt++;
					if (errCnt >= seqLen / 2)
					{
						seqLen += 2;
					}
				}
				idx1++;
				idx2++;
				cnt++;
			}
			return (cnt >= seqLen);
		}

		internal static UInt16 GetWordFromBytes(byte[] data, int offset)
		{
			return (UInt16)((data[offset + 1] << 8) | data[offset]);
		}
		internal static UInt32 GetDwordFromBytes(byte[] data, int offset)
		{
			return (UInt32)((data[offset + 3] << 24) | (data[offset + 2] << 16) | (data[offset + 1] << 8) | data[offset]);
		}

		internal static DateTime ParseFATDateTime(ushort createDate, ushort createTime)
		{
			int year = ((createDate >> 9) & 0x7F) + 1980;
			int month = (createDate >> 5) & 0x0F;
			int day = createDate & 0x1F;
			int hour = (createTime >> 11) & 0x1F;
			int min = (createTime >> 5) & 0x3F;
			int sec = (createTime & 0x1F) * 2;
			try
			{
				return new DateTime(year, month, day, hour, min, sec);
			}
			catch
			{
				return DateTime.MinValue;
			}
		}

		internal static BootSectorInfo BootSectorInfo { get; set; }
		internal static void LBAToCHS(int lba, out int cyl, out int head, out int sec)
		{
			cyl = 0;
			head = 0;
			sec = 0;
			// convert LBA to CHS
			if (BootSectorInfo == null)
			{
				return;
			}
			int sectorsPerTrack = BootSectorInfo.SectorsPerTrack;
			int numHeads = BootSectorInfo.NumHeads;
			if ((sectorsPerTrack == 0) || (numHeads == 0))
			{
				return;
			}
			cyl = lba / (sectorsPerTrack * numHeads);
			int temp = lba % (sectorsPerTrack * numHeads);
			head = temp / sectorsPerTrack;
			sec = (temp % sectorsPerTrack) + 1; // sector numbers start at 1
		}

		internal static int ClusterToLBA(ushort currentCluster)
		{
			return ((currentCluster - 2) * BootSectorInfo.SectorsPerCluster) + BootSectorInfo.DataStartSector;
		}
	}
}
