using System.Windows;
using System.Windows.Media;

namespace HmiTemplates
{
    /// <summary>Base for tools that pick a text by number. Comments are separated by the | character.</summary>
    public class BitComment : HmiControl
    {
        public static readonly DependencyProperty OnTextProperty = Dp.Reg<BitComment, string>(nameof(OnText), "ON");
        public static readonly DependencyProperty OffTextProperty = Dp.Reg<BitComment, string>(nameof(OffText), "OFF");
        public string OnText { get => (string)GetValue(OnTextProperty); set => SetValue(OnTextProperty, value); }
        public string OffText { get => (string)GetValue(OffTextProperty); set => SetValue(OffTextProperty, value); }
    }

    public class WordComment : HmiControl
    {
        public static readonly DependencyProperty IndexProperty = Dp.Reg<WordComment, int>(nameof(Index), 0, Changed);
        public static readonly DependencyProperty CommentsProperty = Dp.Reg<WordComment, string>(nameof(Comments), "", Changed);
        private static readonly DependencyPropertyKey TextKey = DependencyProperty.RegisterReadOnly(
            "Text", typeof(string), typeof(WordComment), new PropertyMetadata(""));
        public static readonly DependencyProperty TextProperty = TextKey.DependencyProperty;

        public int Index { get => (int)GetValue(IndexProperty); set => SetValue(IndexProperty, value); }
        public string Comments { get => (string)GetValue(CommentsProperty); set => SetValue(CommentsProperty, value); }
        public string Text => (string)GetValue(TextProperty);

        private static void Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var c = (WordComment)d;
            string[] list = (c.Comments ?? "").Split('|');
            c.SetValue(TextKey, c.Index >= 0 && c.Index < list.Length ? list[c.Index] : "");
        }
    }

    public class SimpleComment : HmiControl
    {
        public static readonly DependencyProperty TextProperty = Dp.Reg<SimpleComment, string>(nameof(Text), "Comment");
        public string Text { get => (string)GetValue(TextProperty); set => SetValue(TextProperty, value); }
    }

    public class BitPart : HmiControl
    {
        public static readonly DependencyProperty OnImageProperty = Dp.Reg<BitPart, ImageSource>(nameof(OnImage));
        public static readonly DependencyProperty OffImageProperty = Dp.Reg<BitPart, ImageSource>(nameof(OffImage));
        public ImageSource OnImage { get => (ImageSource)GetValue(OnImageProperty); set => SetValue(OnImageProperty, value); }
        public ImageSource OffImage { get => (ImageSource)GetValue(OffImageProperty); set => SetValue(OffImageProperty, value); }
    }

    /// <summary>Shows Images[Index].</summary>
    public class WordPart : HmiControl
    {
        public static readonly DependencyProperty IndexProperty = Dp.Reg<WordPart, int>(nameof(Index), 0, Changed);
        public static readonly DependencyProperty ImagesProperty = Dp.Reg<WordPart, ImageSource[]>(nameof(Images), null, Changed);
        private static readonly DependencyPropertyKey CurrentImageKey = DependencyProperty.RegisterReadOnly(
            nameof(CurrentImage), typeof(ImageSource), typeof(WordPart), new PropertyMetadata(null));
        public static readonly DependencyProperty CurrentImageProperty = CurrentImageKey.DependencyProperty;

        public int Index { get => (int)GetValue(IndexProperty); set => SetValue(IndexProperty, value); }
        public ImageSource[] Images { get => (ImageSource[])GetValue(ImagesProperty); set => SetValue(ImagesProperty, value); }
        public ImageSource CurrentImage => (ImageSource)GetValue(CurrentImageProperty);

        private static void Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var p = (WordPart)d;
            var list = p.Images;
            p.SetValue(CurrentImageKey, list != null && p.Index >= 0 && p.Index < list.Length ? list[p.Index] : null);
        }
    }

    public class DisplayPart : HmiControl
    {
        public static readonly DependencyProperty SourceProperty = Dp.Reg<DisplayPart, ImageSource>(nameof(Source));
        public ImageSource Source { get => (ImageSource)GetValue(SourceProperty); set => SetValue(SourceProperty, value); }
    }
}
