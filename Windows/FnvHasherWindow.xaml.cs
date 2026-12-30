using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace FnvHasherPlugin.Windows
{
    public partial class FnvHasherWindow
    {
        public FnvHasherWindow()
        {
            InitializeComponent();
        }

        #region -- Hex - Base 10 Converter --
        private void HexInput_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                long value = Convert.ToInt64(hexInput.Text, 16);
                BaseTenOutput(value);
            }
            catch (FormatException)
            {
                baseTenOutput.Text = "Not a hexadecimal";
            }
            catch (OverflowException)
            {
                baseTenOutput.Text = "Number is too large";
            }
            catch (ArgumentOutOfRangeException)
            {
                baseTenOutput.Text = "Not a hexadecimal";
            }
        }

        private void BaseTenOutput(long value)
        {
            baseTenOutput.Text = Convert.ToString(value);
        }

        private void BaseTenInput_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                long value = Convert.ToInt64(baseTenInput.Text);
                HexOutput(value);
            }
            catch (FormatException)
            {
                hexOutput.Text = "Not a base 10";
            }
            catch (OverflowException)
            {
                hexOutput.Text = "Number is too large";
            }
        }

        private void HexOutput(long value)
        {
            hexOutput.Text = value.ToString("X8");
        }
        #endregion

        #region -- FNV Hash Converter --
        private void InputText_TextChanged(object sender, TextChangedEventArgs e)
        {
            int value = FNVConvert(inputText.Text);
            OutputHex(value);
            OutputBaseTen(value);
        }

        private static int FNVConvert(string FNVInput)
        {
            int num = 5381;
            int num2 = 33;

            unchecked
            {
                foreach (byte b in FNVInput)
                {
                    num = (num * num2 ^ (int)b);
                }
            }
            return num;
        }

        private void OutputHex(int value)
        {
            outputHex.Text = value.ToString("X8");
        }

        private void OutputBaseTen(int value)
        {
            outputBaseTen.Text = Convert.ToString(value);
        }
        #endregion

        #region -- Identifier to Metadata Identifier Converter --
        private void RandomIdentifierButton_Click(object sender, RoutedEventArgs e)
        {
            Random random = new Random();
            inputEbxAssetIdentifier.Text = Convert.ToString(random.Next(1, 999999999));
        }

        private void InputEbxAssetIdentifier_TextChanged(object sender, TextChangedEventArgs e)
        {
            OutputMetadataIdentifier();
        }

        private void InputMetadataType_TextChanged(object sender, TextChangedEventArgs e)
        {
            OutputMetadataIdentifier();
        }

        private void OutputMetadataIdentifier()
        {
            try
            {
                long num = Convert.ToInt64(inputEbxAssetIdentifier.Text);
                long num2 = FNVConvertMetadata(inputMetadataType.Text);
                outputMetadataIdentifier.Text = Convert.ToString(num ^ num2);
            }
            catch (FormatException)
            {
                outputMetadataIdentifier.Text = "Enter a valid identifier";
            }
            catch (OverflowException)
            {
                outputMetadataIdentifier.Text = "Identifier is too large";
            }
        }

        private static long FNVConvertMetadata(string FNVInput)
        {
            uint hash = unchecked((uint)FNVConvert(FNVInput));
            return (long)hash + 1L;
        }
        #endregion

        #region -- GUID to Metadata Identifier Converter --
        private void InputEbxAssetGuid_TextChanged(object sender, TextChangedEventArgs e)
        {
            OutputMetadataIdentifierTwo();
        }

        private void InputMetadataTypeTwo_TextChanged(object sender, TextChangedEventArgs e)
        {
            OutputMetadataIdentifierTwo();
        }

        private void OutputMetadataIdentifierTwo()
        {
            long num = FNVConvertGUID(inputEbxAssetGuid.Text);
            long num2 = FNVConvertMetadata(inputMetadataTypeTwo.Text);
            outputMetadataIdentifierTwo.Text = Convert.ToString(num ^ num2);
        }

        private static long FNVConvertGUID(string FNVInput)
        {
            uint hash = unchecked((uint)FNVConvert(FNVInput));
            return (long)hash;
        }
        #endregion

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
