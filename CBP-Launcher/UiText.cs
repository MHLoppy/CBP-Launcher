using System;
using System.Resources;
using System.Windows.Markup;

namespace CBPLauncher
{
    [MarkupExtensionReturnType(typeof(string))]
    public sealed class UiText : MarkupExtension
    {
        private static readonly ResourceManager Strings =
            new ResourceManager("CBPLauncher.Properties.UiStrings", typeof(UiText).Assembly);

        private readonly string key;

        public UiText(string key)
        {
            this.key = key;
        }

        public static string Get(string key)
        {
            return Strings.GetString(key);
        }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return Get(key);
        }
    }
}
