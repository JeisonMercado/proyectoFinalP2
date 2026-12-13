using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using GymReserve.BL;
using GymReserve.Entities;
namespace GymReserve.UI
{
using System.Globalization;
static class Program
{
    [STAThread]
    static void Main()
    {
        CultureInfo.CurrentCulture=new CultureInfo("es-DO");
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.ThreadException+=(s,e)=>Vista.Error(e.Exception);
        Application.Run(new FrmLogin());
    }
}
}
