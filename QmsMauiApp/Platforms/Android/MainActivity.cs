using Android.App;
using Android.Content.PM;
using Android.OS;
using QmsMauiApp.Services;

namespace QmsMauiApp
{
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    [assembly: UsesFeature("android.hardware.camera", Required = true)]
    [assembly: UsesFeature("android.hardware.camera.autofocus", Required = true)]
    [assembly: UsesPermission(Android.Manifest.Permission.Camera)]
    public class MainActivity : MauiAppCompatActivity
    {
        protected override async void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            await RequestCameraPermissionAsync();
            await RequestBluetoothPermissionsAsync();
        }

        private async Task RequestCameraPermissionAsync()
        {
            try
            {
                var status = await Permissions.RequestAsync<Permissions.Camera>();
                if (status != PermissionStatus.Granted)
                {
                    Console.WriteLine("Quyền sử dụng camera đã bị từ chối.");
                    // Optionally thông báo người dùng
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi yêu cầu quyền Camera: {ex.Message}");
            }
        }
        private async Task RequestBluetoothPermissionsAsync()
        {
            try
            {
                // Request BLUETOOTH_CONNECT for Android 12+
                if (OperatingSystem.IsAndroidVersionAtLeast(31))
                {
                    var connectStatus = await Permissions.RequestAsync<BluetoothConnectPermission>();
                    if (connectStatus != PermissionStatus.Granted)
                    {
                        // Optionally show a message to the user
                        Console.WriteLine("Quyền BLUETOOTH_CONNECT bị từ chối.");
                    }
                }

                // Request BLUETOOTH for Android 11 and below
                var bluetoothStatus = await Permissions.RequestAsync<Permissions.Bluetooth>();
                if (bluetoothStatus != PermissionStatus.Granted)
                {
                    Console.WriteLine("Quyền Bluetooth bị từ chối.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi yêu cầu quyền Bluetooth: {ex.Message}");
            }
        }
    }
}
