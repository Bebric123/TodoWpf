using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using WpfApp4.Services;

namespace WpfApp4
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            DataService.Instance.Load();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            DataService.Instance.Save();
            base.OnExit(e);
        }
    }
}
