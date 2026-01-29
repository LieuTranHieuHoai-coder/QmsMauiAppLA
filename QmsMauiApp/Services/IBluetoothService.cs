using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QmsMauiApp.Services
{
    public interface IBluetoothService
{
    Task<bool> ConnectToPrinterAsync(string deviceName);
    Task<bool> PrintAsync(string text);
    Task DisconnectAsync();
}
}
