using ButceYonetimOtomasyon.Forms;
using System;
using System.Windows.Forms;

namespace ButceYonetimOtomasyon
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            DevExpress.UserSkins.BonusSkins.Register();
            DevExpress.Skins.SkinManager.EnableFormSkins();

           
            

            
          
             DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle("WXI", "Custom Palette #3"); 

           

            
            Application.Run(new LoginForm());
        }
    }
}