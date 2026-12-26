using System.Buffers.Binary;
using System.Text;

namespace LocalExile.Mods.ZhCnLocalization.Client;

/// <summary>
/// 为异界图鉴的 Alt 命运卡浮层生成内存级根 BaseItemTypes 覆盖。
/// 只改写目标卡片行的 Name 字符串指针并追加新字符串，不增减行、不改其他列、不写盘。
/// 适配 3.29.3d：BaseItemTypes 行宽 374，Id 偏移 0，Name 偏移 32，u32 行数在文件头。
/// </summary>
internal static class BaseItemTypesCardOverlay
{
    private const int RowStride = 374;
    private const int IdOffset = 0;
    private const int NameOffset = 32;
    private const ulong Null64 = 0xFEFEFEFEFEFEFEFEUL;
    private const ulong Null32 = 0xFEFEFEFEUL;
    private const ulong Sentinel = 0xBBBBBBBBBBBBBBBBUL;

    public static byte[]? Build(byte[] rootBytes, byte[] zhBytes, IReadOnlySet<string> targetIds)
    {
        if (!TryGetLayout(rootBytes, out int rootRowCount, out int rootVarStart))
            return null;
        if (!TryGetLayout(zhBytes, out int zhRowCount, out int zhVarStart))
            return null;

        Dictionary<string, string> zhNames = new(StringComparer.Ordinal);
        for (int row = 0; row < zhRowCount; row++)
        {
            int rowBase = 4 + row * RowStride;
            string? id = ReadString(zhBytes, zhVarStart, rowBase + IdOffset);
            string? name = ReadString(zhBytes, zhVarStart, rowBase + NameOffset);
            if (id is { Length: > 0 } && name is { Length: > 0 })
                zhNames[id] = name;
        }

        byte[] patched = (byte[])rootBytes.Clone();
        using MemoryStream appended = new();
        for (int row = 0; row < rootRowCount; row++)
        {
            int rowBase = 4 + row * RowStride;
            string? id = ReadString(rootBytes, rootVarStart, rowBase + IdOffset);
            if (id is null || !targetIds.Contains(id))
                continue;
            string? english = ReadString(rootBytes, rootVarStart, rowBase + NameOffset);
            if (english is not { Length: > 0 } || !zhNames.TryGetValue(id, out string? chinese) || chinese.Length == 0)
                continue;
            string value = chinese + "（" + english + "）";
            while ((appended.Length & 1) != 0)
                appended.WriteByte(0);
            long offset = (long)rootBytes.Length + appended.Position - rootVarStart;
            if (offset < 0)
                return null;
            appended.Write(Encoding.Unicode.GetBytes(value));
            appended.Write([0, 0, 0, 0]);
            BinaryPrimitives.WriteUInt64LittleEndian(patched.AsSpan(rowBase + NameOffset), (ulong)offset);
        }
        if (appended.Length == 0)
            return null;

        byte[] result = new byte[patched.Length + (int)appended.Length];
        Buffer.BlockCopy(patched, 0, result, 0, patched.Length);
        Buffer.BlockCopy(appended.GetBuffer(), 0, result, patched.Length, (int)appended.Length);
        return result;
    }

    private static bool TryGetLayout(byte[] bytes, out int rowCount, out int varStart)
    {
        rowCount = 0;
        varStart = 0;
        if (bytes.Length < 16)
            return false;
        uint rows = BinaryPrimitives.ReadUInt32LittleEndian(bytes);
        if (rows == 0 || rows > 1_000_000)
            return false;
        long start = 4L + (long)rows * RowStride;
        if (start < 0 || start + 8 > bytes.Length)
            return false;
        if (BinaryPrimitives.ReadUInt64LittleEndian(bytes.AsSpan((int)start)) != Sentinel)
            return false;
        rowCount = (int)rows;
        varStart = (int)start;
        return true;
    }

    private static string? ReadString(byte[] bytes, int varStart, int pointerOffset)
    {
        ulong offset = BinaryPrimitives.ReadUInt64LittleEndian(bytes.AsSpan(pointerOffset));
        if (offset is Null64 or Null32)
            return null;
        long pos = (long)varStart + (long)offset;
        if (pos < 0 || pos >= bytes.Length)
            return null;
        int start = (int)pos;
        int end = start;
        while (end + 1 < bytes.Length)
        {
            if (bytes[end] == 0 && bytes[end + 1] == 0)
                break;
            end += 2;
        }
        return Encoding.Unicode.GetString(bytes, start, end - start);
    }
}
