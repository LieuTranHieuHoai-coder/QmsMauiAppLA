using SkiaSharp;
using QRCoder;

namespace QmsMauiApp.Services
{
    public class PdfService : IPdfService
    {
        public async Task<string> CreatePdfAsync(string content, string fileName = null)
        {
            try
            {
                fileName = fileName ?? $"document_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                var documentsPath = FileSystem.Current.CacheDirectory;
                var pdfPath = Path.Combine(documentsPath, fileName);

                using var stream = new FileStream(pdfPath, FileMode.Create);
                using var document = SKDocument.CreatePdf(stream);
                using var canvas = document.BeginPage(280, 400); // Kích thước giấy in nhiệt (80mm)

                // Sử dụng font DejaVu Sans hỗ trợ tiếng Việt
                using var paint = new SKPaint
                {
                    Color = SKColors.Black,
                    TextSize = 14,
                    IsAntialias = true,
                    Typeface = SKTypeface.FromFamilyName("DejaVu Sans", SKFontStyle.Normal)
                };

                var lines = content.Split('\n');
                float y = 50;

                foreach (var line in lines)
                {
                    canvas.DrawText(line, 20, y, paint);
                    y += 20;
                }

                document.EndPage();
                document.Close();

                return pdfPath;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi tạo PDF: {ex.Message}");
                return null;
            }
        }

        public async Task<string> CreateReceiptPdfAsync(string header, string content, string qrData, string bottom, string info)
        {
            try
            {
                var fileName = $"receipt_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                var documentsPath = FileSystem.Current.CacheDirectory;
                var pdfPath = Path.Combine(documentsPath, fileName);

                using var stream = new FileStream(pdfPath, FileMode.Create);
                using var document = SKDocument.CreatePdf(stream);
                using var canvas = document.BeginPage(280, 400); // Kích thước giấy in nhiệt (80mm)

                // Font cho header
                using var headerPaint = new SKPaint
                {
                    Color = SKColors.Black,
                    TextSize = 16,
                    IsAntialias = true,
                    Typeface = SKTypeface.FromFamilyName("DejaVu Sans", SKFontStyle.Bold),
                    TextAlign = SKTextAlign.Center
                };

                // Font cho nội dung thường
                using var normalPaint = new SKPaint
                {
                    Color = SKColors.Black,
                    TextSize = 12,
                    IsAntialias = true,
                    Typeface = SKTypeface.FromFamilyName("DejaVu Sans", SKFontStyle.Normal)
                };

                float y = 30;

                // Vẽ header
                if (!string.IsNullOrEmpty(header))
                {
                    canvas.DrawText(header, 140, y, headerPaint);
                    y += 25;
                }

                // Vẽ nội dung
                if (!string.IsNullOrEmpty(content))
                {
                    var lines = content.Split('\n');
                    foreach (var line in lines)
                    {
                        canvas.DrawText(line, 20, y, normalPaint);
                        y += 18;
                    }
                    y += 10;
                }

                // Vẽ QR Code
                if (!string.IsNullOrEmpty(qrData))
                {
                    try
                    {
                        var qrGenerator = new QRCodeGenerator();
                        var qrCodeData = qrGenerator.CreateQrCode(qrData, QRCodeGenerator.ECCLevel.Q);
                        var qrCode = new PngByteQRCode(qrCodeData);
                        var qrCodeBytes = qrCode.GetGraphic(20);

                        using var qrImage = SKImage.FromEncodedData(qrCodeBytes);
                        var qrRect = new SKRect(90, y, 190, y + 100); // QR code 100x100
                        canvas.DrawImage(qrImage, qrRect);
                        y += 110;

                        // Vẽ text dưới QR
                        using var qrTextPaint = new SKPaint
                        {
                            Color = SKColors.Black,
                            TextSize = 10,
                            IsAntialias = true,
                            Typeface = SKTypeface.FromFamilyName("DejaVu Sans", SKFontStyle.Normal),
                            TextAlign = SKTextAlign.Center
                        };
                        canvas.DrawText(qrData, 140, y, qrTextPaint);
                        y += 20;
                    }
                    catch (Exception qrEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"Lỗi tạo QR code: {qrEx.Message}");
                    }
                }

                // Vẽ info
                if (!string.IsNullOrEmpty(info))
                {
                    var infoLines = info.Split('\n');
                    foreach (var line in infoLines)
                    {
                        canvas.DrawText(line, 20, y, normalPaint);
                        y += 18;
                    }
                }

                // Vẽ bottom
                if (!string.IsNullOrEmpty(bottom))
                {
                    y += 10;
                    var bottomLines = bottom.Split('\n');
                    foreach (var line in bottomLines)
                    {
                        canvas.DrawText(line, 20, y, normalPaint);
                        y += 18;
                    }
                }

                document.EndPage();
                document.Close();

                return pdfPath;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi tạo PDF receipt: {ex.Message}");
                return null;
            }
        }

        public async Task<string> ConvertPdfToPngAsync(string header, string content, string qrData, string bottom, string info)
        {
            try
            {
                var documentsPath = FileSystem.Current.CacheDirectory;
                var pngPath = Path.Combine(documentsPath, $"receipt_{DateTime.Now:yyyyMMdd_HHmmss}.png");

                using var bitmap = new SKBitmap(280, 400); // Kích thước giấy in nhiệt
                using var canvas = new SKCanvas(bitmap);
                canvas.Clear(SKColors.White);

                // Font settings
                using var headerPaint = new SKPaint
                {
                    Color = SKColors.Black,
                    TextSize = 16,
                    IsAntialias = true,
                    Typeface = SKTypeface.FromFamilyName("DejaVu Sans", SKFontStyle.Bold),
                    TextAlign = SKTextAlign.Center
                };
                using var normalPaint = new SKPaint
                {
                    Color = SKColors.Black,
                    TextSize = 12,
                    IsAntialias = true,
                    Typeface = SKTypeface.FromFamilyName("DejaVu Sans", SKFontStyle.Normal)
                };
                using var qrTextPaint = new SKPaint
                {
                    Color = SKColors.Black,
                    TextSize = 10,
                    IsAntialias = true,
                    Typeface = SKTypeface.FromFamilyName("DejaVu Sans", SKFontStyle.Normal),
                    TextAlign = SKTextAlign.Center
                };

                float y = 30;

                // Vẽ header
                if (!string.IsNullOrEmpty(header))
                {
                    canvas.DrawText(header, 140, y, headerPaint);
                    y += 25;
                }

                // Vẽ nội dung
                if (!string.IsNullOrEmpty(content))
                {
                    var lines = content.Split('\n');
                    foreach (var line in lines)
                    {
                        canvas.DrawText(line, 20, y, normalPaint);
                        y += 18;
                    }
                    y += 10;
                }

                // Vẽ QR Code
                if (!string.IsNullOrEmpty(qrData))
                {
                    try
                    {
                        var qrGenerator = new QRCodeGenerator();
                        var qrCodeData = qrGenerator.CreateQrCode(qrData, QRCodeGenerator.ECCLevel.Q);
                        var qrCode = new PngByteQRCode(qrCodeData);
                        var qrCodeBytes = qrCode.GetGraphic(20);

                        using var qrImage = SKImage.FromEncodedData(qrCodeBytes);
                        var qrRect = new SKRect(90, y, 190, y + 100);
                        canvas.DrawImage(qrImage, qrRect);
                        y += 110;

                        canvas.DrawText(qrData, 140, y, qrTextPaint);
                        y += 20;
                    }
                    catch (Exception qrEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"Lỗi tạo QR code: {qrEx.Message}");
                    }
                }

                // Vẽ info
                if (!string.IsNullOrEmpty(info))
                {
                    var infoLines = info.Split('\n');
                    foreach (var line in infoLines)
                    {
                        canvas.DrawText(line, 20, y, normalPaint);
                        y += 18;
                    }
                }

                // Vẽ bottom
                if (!string.IsNullOrEmpty(bottom))
                {
                    y += 10;
                    var bottomLines = bottom.Split('\n');
                    foreach (var line in bottomLines)
                    {
                        canvas.DrawText(line, 20, y, normalPaint);
                        y += 18;
                    }
                }

                // Lưu bitmap thành PNG
                using var image = SKImage.FromBitmap(bitmap);
                using var data = image.Encode(SKEncodedImageFormat.Png, 100);
                using var stream = File.OpenWrite(pngPath);
                data.SaveTo(stream);

                return pngPath;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi chuyển đổi sang PNG: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> PrintPdfAsync(string pdfPath)
        {
            try
            {
                if (!File.Exists(pdfPath))
                {
                    System.Diagnostics.Debug.WriteLine("File PDF không tồn tại");
                    return false;
                }

                // Mở PDF bằng ứng dụng mặc định
                await Launcher.OpenAsync(new OpenFileRequest
                {
                    File = new ReadOnlyFile(pdfPath),
                    Title = "In PDF"
                });

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi in PDF: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> PrintPngAsync(string pngPath)
        {
            try
            {
                if (!File.Exists(pngPath))
                {
                    System.Diagnostics.Debug.WriteLine("File PNG không tồn tại");
                    return false;
                }

                // Mở PNG bằng ứng dụng mặc định
                await Launcher.OpenAsync(new OpenFileRequest
                {
                    File = new ReadOnlyFile(pngPath),
                    Title = "In PNG"
                });

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi in PNG: {ex.Message}");
                return false;
            }
        }
    }
}