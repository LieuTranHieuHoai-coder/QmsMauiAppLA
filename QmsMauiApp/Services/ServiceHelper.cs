using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QmsMauiApp.Services
{
    public static class ServiceHelper
    {
        public static T GetService<T>() => Current.GetService<T>();

        [Obsolete]
        public static IServiceProvider Current =>
            MauiApplication.Current.Services;
    }
}
