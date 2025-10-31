using System.IO;
using System.Windows;

namespace DOAXVV_Patch {
	internal class DOAXVV {

		private readonly string path;
		private readonly bool isOriginal = false; // Is 1920 * 1080, and fov is original.

		private long fovOffset = 0;
		private long resOffset = 0;

		private bool fovPatched = false;
		private float fovMin = 0.0f;
		private float fovMax = 0.0f;
		private uint width = 0;
		private uint height = 0;

		private DOAXVV(string path) {
			this.path = path;
			Read();
			if (!fovPatched && width == 1920 && height == 1080) {
				isOriginal = true;
			}
		}

		public static DOAXVV? Load(string path) {
			if (!File.Exists(path))
				return null;
			DOAXVV? res;
			try {
				res = new DOAXVV(path);
			}
			catch {
				res = null;
			}
			return res;
		}

		public void Get(out float fovMin, out float fovMax, out uint width, out uint height) {
			fovMin = this.fovMin;
			fovMax = this.fovMax;
			width = this.width;
			height = this.height;
		}

		public void Patch(float newFovMin, float newFovMax, uint newWidth, uint newHeight) {
			MakeBackup();
			using FileStream stream = new(path, FileMode.Open, FileAccess.Write);
			using BinaryWriter writer = new(stream);
			if (fovOffset != 0 && (float.Abs(newFovMax - fovMax) > 0.01f || float.Abs(newFovMin - fovMin) > 0.01f)) {
				stream.Position = fovOffset;
				writer.Write(newFovMax);
				writer.Write(newFovMin);
				writer.Write((float)(newFovMax < (Math.PI / 6.0) ? (Math.PI / 6.0) : newFovMax));
				fovMin = newFovMin;
				fovMax = newFovMax;
			}
			if (resOffset != 0 && (newWidth != width || newHeight != height)) {
				stream.Position = resOffset;
				writer.Write(newWidth);
				writer.Write(newHeight);
				width = newWidth;
				height = newHeight;
			}
		}

		private void Read() {
			using FileStream stream = new(path, FileMode.Open, FileAccess.Read);
			using BinaryReader reader = new(stream);

			while (true) {
				var bx = reader.ReadUInt64();
				var by = reader.ReadUInt64();
				if (bx != 0xBE32B8C33D75C28F || by != 0x3E32B8C33E860A92)
					continue;

				bx = reader.ReadUInt64();
				by = reader.ReadUInt64();
				if (bx != 0x408000003F666666 || by != 0x40E0000040A00000)
					continue;

				bx = reader.ReadUInt64();
				by = reader.ReadUInt64();
				if (bx != 0x3F80000000000001 || by != 0x3F860A92BF860A92)
					continue;

				bx = reader.ReadUInt64();
				by = reader.ReadUInt64();
				if (bx != 0x3F91361EBF860A92 || by != 0x3EDF66F3BF860A92)
					continue;

				bx = reader.ReadUInt64();
				var b0 = reader.ReadUInt32();
				var b1 = reader.ReadUInt32();
				if (bx != 0x3DB2B8C340351EB8)
					continue;

				var b2 = reader.ReadUInt32();
				var b3 = reader.ReadUInt32();
				reader.ReadUInt64();

				if (b1 != 0x3EB2B8C3 || b2 != 0x3E32B8C3 || b3 != 0x3F060A92) {
					fovPatched = true;
				}
				fovMin = BitConverter.ToSingle(BitConverter.GetBytes(b2), 0);
				fovMax = BitConverter.ToSingle(BitConverter.GetBytes(b1), 0);

				fovOffset = stream.Position - 4 * 5;
				break;
			}
			while (true) {
				{ // ?, ?, 960, 540
					var bx = reader.ReadUInt64();
					var by = reader.ReadUInt64();
					if (bx != 0x10100000002 || by != 0x21C000003C0)
						continue;
				}
				{ // ?, 1280, 720, ?
					var bx = reader.ReadUInt64();
					var by = reader.ReadUInt64();
					if (bx != 0x50000000010 || by != 0x12000002D0)
						continue;
				}
				// ****, ****, ?, 3840
				var b0 = reader.ReadUInt64();
				var b1 = reader.ReadUInt64();
				if (b1 != 0xF0000000015)
					continue;
				{ // 2160, ?, ?, ?
					var bx = reader.ReadUInt64();
					var by = reader.ReadUInt64();
					if (bx != 0x2E00000870 || by != 0x10000000100)
						continue;
				}

				width = (uint)(b0 & 0xFFFFFFFF);
				height = (uint)((b0 >> 32) & 0xFFFFFFFF);

				resOffset = stream.Position - 8 * 4;
				break;
			}
		}

		private void MakeBackup() {
			if (isOriginal) {
				File.Copy(path, path + ".bak", true);
			}
		}
	}
}
