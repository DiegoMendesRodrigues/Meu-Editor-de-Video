// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MeuEditorDeVideo.MediaEngine.Recording.Zoom;

namespace MeuEditorDeVideo.MediaEngine.Recording;

/// <summary>Windows: lê a imagem de um cursor (HCURSOR) para um <see cref="CursorSprite"/> BGRA com alfa.</summary>
[SupportedOSPlatform("windows")]
internal static partial class WindowsCursorSprites
{
    public static CursorSprite? Read(IntPtr cursor)
    {
        if (!GetIconInfo(cursor, out var icon)) return null;
        var dc = GetDC(IntPtr.Zero);
        try
        {
            var monochrome = icon.ColorBitmap == IntPtr.Zero;
            if (!GetObjectW(monochrome ? icon.MaskBitmap : icon.ColorBitmap, Marshal.SizeOf<Bitmap>(), out var bm)) return null;
            var width = bm.Width;
            var height = monochrome ? bm.Height / 2 : bm.Height;
            if (width <= 0 || height <= 0 || width > 512 || height > 512) return null;

            var pixels = new byte[width * height * 4];
            if (monochrome)
            {
                // Máscara com o dobro da altura: em cima a máscara E, embaixo a máscara OU exclusivo.
                var both = ReadBits(dc, icon.MaskBitmap, width, height * 2);
                if (both is null) return null;
                for (var i = 0; i < width * height; i++)
                {
                    var and = both[i * 4] != 0;
                    var xor = both[(width * height + i) * 4] != 0;
                    var o = i * 4;
                    if (and && !xor) continue; // transparente
                    var value = (byte)(xor ? 255 : 0);
                    pixels[o] = pixels[o + 1] = pixels[o + 2] = value;
                    pixels[o + 3] = 255;
                }
            }
            else
            {
                var color = ReadBits(dc, icon.ColorBitmap, width, height);
                if (color is null) return null;
                var hasAlpha = false;
                for (var i = 3; i < color.Length; i += 4)
                {
                    if (color[i] == 0) continue;
                    hasAlpha = true;
                    break;
                }
                Buffer.BlockCopy(color, 0, pixels, 0, pixels.Length);
                if (!hasAlpha)
                {
                    var mask = ReadBits(dc, icon.MaskBitmap, width, height);
                    for (var i = 0; i < width * height; i++)
                        pixels[i * 4 + 3] = (byte)(mask is not null && mask[i * 4] != 0 ? 0 : 255);
                }
            }
            return new CursorSprite(width, height, icon.HotspotX, icon.HotspotY, pixels);
        }
        finally
        {
            _ = ReleaseDC(IntPtr.Zero, dc);
            if (icon.ColorBitmap != IntPtr.Zero) DeleteObject(icon.ColorBitmap);
            if (icon.MaskBitmap != IntPtr.Zero) DeleteObject(icon.MaskBitmap);
        }
    }

    private static byte[]? ReadBits(IntPtr dc, IntPtr bitmap, int width, int height)
    {
        var info = new BitmapInfoHeader { Size = Marshal.SizeOf<BitmapInfoHeader>(), Width = width, Height = -height, Planes = 1, BitCount = 32 };
        var buffer = new byte[width * height * 4];
        return GetDIBits(dc, bitmap, 0, (uint)height, buffer, ref info, 0) == height ? buffer : null;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct IconInfo
    {
        public int IsIcon;
        public int HotspotX;
        public int HotspotY;
        public IntPtr MaskBitmap;
        public IntPtr ColorBitmap;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Bitmap
    {
        public int Type;
        public int Width;
        public int Height;
        public int WidthBytes;
        public short Planes;
        public short BitsPixel;
        public IntPtr Bits;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct BitmapInfoHeader
    {
        public int Size;
        public int Width;
        public int Height;
        public short Planes;
        public short BitCount;
        public int Compression;
        public int SizeImage;
        public int XPelsPerMeter;
        public int YPelsPerMeter;
        public int ClrUsed;
        public int ClrImportant;
    }

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GetIconInfo(IntPtr icon, out IconInfo info);

    [LibraryImport("user32.dll")]
    private static partial IntPtr GetDC(IntPtr hwnd);

    [LibraryImport("user32.dll")]
    private static partial int ReleaseDC(IntPtr hwnd, IntPtr dc);

    [LibraryImport("gdi32.dll", EntryPoint = "GetObjectW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GetObjectW(IntPtr handle, int size, out Bitmap bitmap);

    [LibraryImport("gdi32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool DeleteObject(IntPtr handle);

    [LibraryImport("gdi32.dll")]
    private static partial int GetDIBits(IntPtr dc, IntPtr bitmap, uint start, uint lines, [Out] byte[] bits, ref BitmapInfoHeader info, uint usage);
}
