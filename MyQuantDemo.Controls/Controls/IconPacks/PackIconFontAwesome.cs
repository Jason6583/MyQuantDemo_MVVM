namespace MyQuantDemo.Controls.IconPacks
{
    /// <summary>
    /// Icons from the FontAwesome Icons project, <see><cref>http://fontawesome.io</cref></see>.
    /// </summary>
    public class PackIconFontAwesome : PackIconControl<PackIconFontAwesomeKind>
    {
        public PackIconFontAwesome() : base(PackIconFontAwesomeDataFactory.Create)
        {
        }
    }
}