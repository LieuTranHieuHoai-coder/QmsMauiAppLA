using Android.Bluetooth;
using Java.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Android.Content;
using Android.OS;
using System.Security;
using AndroidX.Core.App;
using CurrieTechnologies.Razor.SweetAlert2;
using SkiaSharp;

namespace QmsMauiApp.Services
{
    public class BluetoothPrinterService : IBluetoothPrinterService
    {
        private const string UUIDString = "00001101-0000-1000-8000-00805F9B34FB";
        private BluetoothSocket _currentSocket;
        private readonly SemaphoreSlim _socketSemaphore = new SemaphoreSlim(1, 1);

        // Hàm chuyển đổi bitmap sang monochrome 1-bit
        private static byte[] ConvertToMonochrome(SKBitmap bitmap)
        {
            int width = bitmap.Width;
            int height = bitmap.Height;
            var result = new List<byte>();

            // Chuyển đổi sang monochrome 1-bit
            for (int y = 0; y < height; y++)
            {
                byte currentByte = 0;
                int bitPosition = 7;

                for (int x = 0; x < width; x++)
                {
                    var pixel = bitmap.GetPixel(x, y);
                    // Chuyển thành đen (0) hoặc trắng (1) dựa trên độ sáng
                    bool isBlack = (pixel.Red * 0.3 + pixel.Green * 0.59 + pixel.Blue * 0.11) < 128;
                    if (isBlack)
                    {
                        currentByte |= (byte)(1 << bitPosition);
                    }

                    bitPosition--;
                    if (bitPosition < 0 || x == width - 1)
                    {
                        result.Add(currentByte);
                        currentByte = 0;
                        bitPosition = 7;
                    }
                }
            }

            return result.ToArray();
        }

        public async Task<bool> IsConnectedAsync()
        {
            await _socketSemaphore.WaitAsync();
            try
            {
                if (_currentSocket?.IsConnected == true)
                {
                    Console.WriteLine("Kết nối Bluetooth hiện tại vẫn hoạt động.");
                    return true;
                }
                else
                {
                    Console.WriteLine("Không có kết nối Bluetooth hoặc kết nối đã bị đóng.");
                    CleanupSocket();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi kiểm tra kết nối hiện tại: {ex.Message}");
                CleanupSocket();
            }
            finally
            {
                _socketSemaphore.Release();
            }

            return await ConnectToPrinterAsync();
        }

        public async Task<bool> CheckBluetoothPermissionsAsync()
        {
            try
            {
                if (DeviceInfo.Platform != DevicePlatform.Android)
                {
                    Console.WriteLine("Bluetooth chỉ hỗ trợ trên Android.");
                    return false;
                }

                if (OperatingSystem.IsAndroidVersionAtLeast(31))
                {
                    var connectStatus = await Permissions.CheckStatusAsync<BluetoothConnectPermission>();
                    if (connectStatus != PermissionStatus.Granted)
                    {
                        bool shouldShowRationale = ActivityCompat.ShouldShowRequestPermissionRationale(Platform.CurrentActivity, "android.permission.BLUETOOTH_CONNECT");
                        Console.WriteLine($"BLUETOOTH_CONNECT status: {connectStatus}, ShouldShowRationale: {shouldShowRationale}");

                        if (shouldShowRationale)
                        {
                            Console.WriteLine("Cần giải thích lý do yêu cầu quyền BLUETOOTH_CONNECT.");
                        }

                        connectStatus = await Permissions.RequestAsync<BluetoothConnectPermission>();
                        if (connectStatus != PermissionStatus.Granted)
                        {
                            Console.WriteLine("Quyền BLUETOOTH_CONNECT bị từ chối.");
                            bool isPermanentlyDenied = !ActivityCompat.ShouldShowRequestPermissionRationale(Platform.CurrentActivity, "android.permission.BLUETOOTH_CONNECT");
                            if (isPermanentlyDenied)
                            {
                                Console.WriteLine("Quyền BLUETOOTH_CONNECT bị từ chối vĩnh viễn. Cần mở cài đặt.");
                            }
                            return false;
                        }
                    }
                }
                else
                {
                    var bluetoothStatus = await Permissions.CheckStatusAsync<Permissions.Bluetooth>();
                    if (bluetoothStatus != PermissionStatus.Granted)
                    {
                        bluetoothStatus = await Permissions.RequestAsync<Permissions.Bluetooth>();
                        if (bluetoothStatus != PermissionStatus.Granted)
                        {
                            Console.WriteLine("Quyền Bluetooth bị từ chối.");
                            return false;
                        }
                    }
                }

                Console.WriteLine("Tất cả quyền Bluetooth đã được cấp.");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi kiểm tra quyền Bluetooth: {ex.Message}");
                return false;
            }
        }

        private async Task<bool> ConnectToPrinterAsync(CancellationToken cancellationToken = default)
        {
            if (DeviceInfo.Platform != DevicePlatform.Android)
            {
                Console.WriteLine("Bluetooth chỉ hỗ trợ trên Android.");
                return false;
            }

            if (!await CheckBluetoothPermissionsAsync())
            {
                Console.WriteLine("Thiếu quyền Bluetooth cần thiết.");
                return false;
            }

            BluetoothAdapter adapter = BluetoothAdapter.DefaultAdapter;
            if (adapter == null || !adapter.IsEnabled)
            {
                Console.WriteLine("Bluetooth không khả dụng hoặc chưa bật.");
                return false;
            }

            BluetoothDevice device = null;
            try
            {
                // Tự động tìm thiết bị đầu tiên có thể kết nối (thường là máy in)
                device = adapter.BondedDevices?.FirstOrDefault();
            }
            catch (SecurityException ex)
            {
                Console.WriteLine($"Lỗi quyền khi truy cập BondedDevices: {ex.Message}");
                return false;
            }

            if (device == null)
            {
                Console.WriteLine("Không tìm thấy thiết bị Bluetooth nào đã được ghép nối.");
                return false;
            }

            await _socketSemaphore.WaitAsync(cancellationToken);
            try
            {
                if (_currentSocket?.IsConnected == true)
                {
                    return true;
                }

                try
                {
                    var uuid = UUID.FromString(UUIDString);
                    _currentSocket = device.CreateRfcommSocketToServiceRecord(uuid);

                    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
                    using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cts.Token, cancellationToken);
                    await _currentSocket.ConnectAsync().WaitAsync(linkedCts.Token);

                    Console.WriteLine($"Kết nối thành công đến thiết bị '{device.Name}'.");
                    return true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Lỗi khi kết nối Bluetooth đến thiết bị '{device?.Name}': {ex.Message}");
                    CleanupSocket();
                    return false;
                }
            }
            finally
            {
                _socketSemaphore.Release();
            }
        }

        private void CleanupSocket()
        {
            try
            {
                _currentSocket?.Close();
                _currentSocket?.Dispose();
                _currentSocket = null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi đóng socket Bluetooth: {ex.Message}");
            }
        }

        private async Task<bool> SendDataAsync(byte[] data, CancellationToken cancellationToken = default)
        {
            if (!await ConnectToPrinterAsync(cancellationToken))
            {
                return false;
            }

            await _socketSemaphore.WaitAsync(cancellationToken);
            try
            {
                if (_currentSocket?.IsConnected != true)
                {
                    return false;
                }

                using var outputStream = _currentSocket.OutputStream;
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cts.Token, cancellationToken);

                await outputStream.WriteAsync(data, 0, data.Length, linkedCts.Token);
                await outputStream.FlushAsync(linkedCts.Token);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi gửi dữ liệu đến máy in: {ex.Message}");
                CleanupSocket();
                return false;
            }
            finally
            {
                _socketSemaphore.Release();
            }
        }

        public async Task PrintHeaderAsync(string text)
        {
            if (!await CheckBluetoothPermissionsAsync())
            {
                Console.WriteLine("Thiếu quyền Bluetooth để in header.");
                return;
            }

            try
            {
                List<byte> commandBytes = new List<byte>
                {
                    0x1B, 0x40, // Khởi tạo máy in
                    0x1B, 0x61, 0x01, // Căn giữa
                    0x1D, 0x21, 0x11 // Kích thước chữ
                };

                commandBytes.AddRange(Encoding.UTF8.GetBytes(text + "\n"));
                commandBytes.AddRange(new byte[] { 0x1B, 0x21, 0x00 }); // Reset và xuống dòng

                await SendDataAsync(commandBytes.ToArray());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi in header: {ex.Message}");
            }
        }

        public async Task PrintAsync(string text)
        {
            if (!await CheckBluetoothPermissionsAsync())
            {
                Console.WriteLine("Thiếu quyền Bluetooth để in văn bản.");
                return;
            }

            try
            {
                List<byte> commandBytes = new List<byte>
                {
                    0x1B, 0x61, 0x00 // Căn trái
                };

                commandBytes.AddRange(Encoding.UTF8.GetBytes(text + "\n"));
                commandBytes.AddRange(new byte[] { 0x0A }); // 2 dòng trống

                await SendDataAsync(commandBytes.ToArray());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi in văn bản: {ex.Message}");
            }
        }

        public async Task PrintQrCodeAsync(string data)
        {
            if (!await CheckBluetoothPermissionsAsync())
            {
                Console.WriteLine("Thiếu quyền Bluetooth để in QR code.");
                return;
            }

            try
            {
                List<byte> commandBytes = new List<byte>
                {
                    0x1B, 0x40,                // Initialize printer
                    0x1B, 0x61, 0x01,          // Căn giữa ngay từ đầu
                    0x0A, 0x1B, 0x4A, 0x10     // Feed giấy để xóa buffer nếu máy in lỗi
                };

                // QR size - đặt kích thước QR code lớn hơn để dễ căn giữa
                commandBytes.AddRange(new byte[] { 0x1D, 0x28, 0x6B, 3, 0, 49, 67, 12 });

                // Error correction
                commandBytes.AddRange(new byte[] { 0x1D, 0x28, 0x6B, 3, 0, 49, 69, 48 });

                // Store QR data
                byte[] qrData = Encoding.UTF8.GetBytes(data);
                int storeLength = qrData.Length + 3;
                byte pL = (byte)(storeLength & 0xFF);
                byte pH = (byte)((storeLength >> 8) & 0xFF);
                commandBytes.AddRange(new byte[] { 0x1D, 0x28, 0x6B, pL, pH, 49, 80, 48 });
                commandBytes.AddRange(qrData);

                // Print QR code
                commandBytes.AddRange(new byte[] { 0x1D, 0x28, 0x6B, 3, 0, 49, 81, 48 });

                // Đảm bảo căn giữa cho text dưới QR code
                commandBytes.AddRange(new byte[] { 0x0A }); // Xuống dòng
                commandBytes.AddRange(new byte[] { 0x1B, 0x61, 0x01 }); // Căn giữa một lần nữa
                //commandBytes.AddRange(Encoding.UTF8.GetBytes(data));

                // Reset căn lề và feed 2 lines
                commandBytes.AddRange(new byte[] { 0x1B, 0x61, 0x00 }); // Reset về căn trái

                await SendDataAsync(commandBytes.ToArray());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi in QR: {ex.Message}");
            }
        }

        public async Task PrintBottomAsync(string text)
        {
            if (!await CheckBluetoothPermissionsAsync())
            {
                Console.WriteLine("Thiếu quyền Bluetooth để in bottom.");
                return;
            }

            try
            {
                List<byte> commandBytes = new List<byte>
                {
                    0x1B, 0x61, 0x00 // Căn trái
                };

                commandBytes.AddRange(Encoding.UTF8.GetBytes(text + "\n"));
                commandBytes.AddRange(new byte[] { 0x0A, 0x0A, 0x0A, 0x0A, 0x0A }); // 5 dòng trống

                await SendDataAsync(commandBytes.ToArray());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi in bottom: {ex.Message}");
            }
        }

        public async Task PrintInfoAsync(string text)
        {
            if (!await CheckBluetoothPermissionsAsync())
            {
                Console.WriteLine("Thiếu quyền Bluetooth để in info.");
                return;
            }

            try
            {
                List<byte> commandBytes = new List<byte>
                {
                    0x1B, 0x61, 0x00 // Căn trái
                };

                commandBytes.AddRange(Encoding.UTF8.GetBytes(text + "\n"));
                commandBytes.AddRange(new byte[] { 0x0A }); // 1 dòng trống

                await SendDataAsync(commandBytes.ToArray());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi in info: {ex.Message}");
            }
        }

        public async Task PrintTextAsImageAsync(string text)
        {
            if (!await CheckBluetoothPermissionsAsync())
            {
                Console.WriteLine("Thiếu quyền Bluetooth để in hình ảnh.");
                return;
            }

            try
            {
                // Tách chuỗi thành các dòng
                var lines = text.Split(new[] { '\n' });
                int lineHeight = 35; // Chiều cao mỗi dòng (tùy chỉnh theo kích thước chữ)
                int padding = 2; // Khoảng cách lề
                int textSize = 30; // Kích thước chữ
                int canvasHeight = lines.Length * lineHeight + padding * 2; // Chiều cao canvas
                int canvasWidth = 384; // Khổ giấy 58mm ~ 384px

                // Tạo bitmap
                using var surface = SKSurface.Create(new SKImageInfo(canvasWidth, canvasHeight));
                var canvas = surface.Canvas;
                canvas.Clear(SKColors.White);

                // Vẽ từng dòng văn bản
                using var paint = new SKPaint
                {
                    TextSize = textSize,
                    IsAntialias = true,
                    Color = SKColors.Black
                };

                for (int i = 0; i < lines.Length; i++)
                {
                    canvas.DrawText(lines[i], padding, padding + (i + 1) * lineHeight, paint);
                }

                using var image = surface.Snapshot();
                using var bitmap = SKBitmap.Decode(image.Encode());

                // Chuyển đổi bitmap sang monochrome
                byte[] monochromeData = ConvertToMonochrome(bitmap);

                // Gửi lệnh in hình ảnh
                List<byte> commandBytes = new List<byte>
                {
                    0x1B, 0x40, // Khởi tạo máy in
                    0x1B, 0x61, 0x01 // Căn giữa
                };

                // Lệnh GS v 0 cho in bitmap
                int width = canvasWidth / 8; // 384px = 48 bytes
                int height = canvasHeight;
                commandBytes.AddRange(new byte[] { 0x1D, 0x76, 0x30, 0x00, (byte)(width % 256), (byte)(width / 256), (byte)(height % 256), (byte)(height / 256) });
                commandBytes.AddRange(monochromeData);
                commandBytes.AddRange(new byte[] { 0x0A, 0x0A }); // 2 dòng trống

                await SendDataAsync(commandBytes.ToArray());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi in hình ảnh: {ex.Message}");
            }
        }

        public void Dispose()
        {
            CleanupSocket();
            _socketSemaphore.Dispose();
        }
    }

    public class BluetoothConnectPermission : Permissions.BasePlatformPermission
    {
        public override (string androidPermission, bool isRuntime)[] RequiredPermissions
        {
            get
            {
                if (OperatingSystem.IsAndroidVersionAtLeast(31))
                {
                    return new[] { ("android.permission.BLUETOOTH_CONNECT", true) };
                }
                return Array.Empty<(string, bool)>();
            }
        }
    }
}