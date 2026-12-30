using FnvHasherPlugin.Windows;
using Frosty.Core;
using Frosty.Hash;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FnvHasherPlugin
{
    public class FnvHasher : MenuExtension
    {
        public override string TopLevelMenuName => "Tools";
        public override string SubLevelMenuName => null;
        public override string MenuItemName => "Fnv Hasher";
        public override RelayCommand MenuItemClicked => new RelayCommand((o) =>
        {
            FnvHasherWindow window = new FnvHasherWindow();
            window.ShowDialog();
        });
    }
}
