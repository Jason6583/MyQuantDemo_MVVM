using System.Windows;

namespace MyQuantDemo.Controls.IconPacks
{
    /// <summary>
    /// Icons from the Material Design Icons project, <see><cref>https://materialdesignicons.com/</cref></see>.
    /// </summary>
    public class PackIconMaterialLight : PackIconControl<PackIconMaterialLightKind>
    {
        static PackIconMaterialLight()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(PackIconMaterialLight), new FrameworkPropertyMetadata(typeof(PackIconMaterialLight)));
        }

        public PackIconMaterialLight() : base(PackIconMaterialLightDataFactory.Create)
        {
        }
    }
}