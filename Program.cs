using System.Text;
using System.Text.RegularExpressions;

// ---------- Task 1: Adapter ----------
public class Logger
{
    public void Log(string message) => WriteColored(message, ConsoleColor.Green);
    public void Error(string message) => WriteColored(message, ConsoleColor.Red);
    public void Warn(string message) => WriteColored(message, ConsoleColor.DarkYellow);

    private static void WriteColored(string message, ConsoleColor color)
    {
        var old = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ForegroundColor = old;
    }
}

public class FileWriter
{
    private readonly string _path;

    public FileWriter(string path)
    {
        _path = path;
    }

    public void Write(string text)
    {
        File.AppendAllText(_path, text);
    }

    public void WriteLine(string text)
    {
        File.AppendAllText(_path, text + Environment.NewLine);
    }
}

public class FileLoggerAdapter
{
    private readonly FileWriter _writer;

    public FileLoggerAdapter(FileWriter writer)
    {
        _writer = writer;
    }

    public void Log(string message) => _writer.WriteLine("[INFO] " + message);
    public void Error(string message) => _writer.WriteLine("[ERROR] " + message);
    public void Warn(string message) => _writer.WriteLine("[WARN] " + message);
}

// ---------- Task 2: Decorator ----------
public abstract class Hero
{
    public abstract string Name { get; }
    public abstract int Power { get; }
    public abstract string GetDescription();
}

public class Warrior : Hero
{
    public override string Name => "Warrior";
    public override int Power => 20;
    public override string GetDescription() => $"{Name} (Power: {Power})";
}

public class Mage : Hero
{
    public override string Name => "Mage";
    public override int Power => 15;
    public override string GetDescription() => $"{Name} (Power: {Power})";
}

public class Paladin : Hero
{
    public override string Name => "Paladin";
    public override int Power => 18;
    public override string GetDescription() => $"{Name} (Power: {Power})";
}

public abstract class HeroDecorator : Hero
{
    protected readonly Hero Hero;

    protected HeroDecorator(Hero hero)
    {
        Hero = hero;
    }
}

public class SwordDecorator : HeroDecorator
{
    public SwordDecorator(Hero hero) : base(hero) { }
    public override string Name => Hero.Name;
    public override int Power => Hero.Power + 7;
    public override string GetDescription() => Hero.GetDescription() + ", Sword(+7)";
}

public class ArmorDecorator : HeroDecorator
{
    public ArmorDecorator(Hero hero) : base(hero) { }
    public override string Name => Hero.Name;
    public override int Power => Hero.Power + 5;
    public override string GetDescription() => Hero.GetDescription() + ", Armor(+5)";
}

public class ArtifactDecorator : HeroDecorator
{
    public ArtifactDecorator(Hero hero) : base(hero) { }
    public override string Name => Hero.Name;
    public override int Power => Hero.Power + 10;
    public override string GetDescription() => Hero.GetDescription() + ", Artifact(+10)";
}

// ---------- Task 3: Bridge ----------
public interface IRenderer
{
    void Render(string shapeName);
}

public class VectorRenderer : IRenderer
{
    public void Render(string shapeName) => Console.WriteLine($"Drawing {shapeName} as vectors");
}

public class RasterRenderer : IRenderer
{
    public void Render(string shapeName) => Console.WriteLine($"Drawing {shapeName} as pixels");
}

public abstract class Shape
{
    protected readonly IRenderer Renderer;

    protected Shape(IRenderer renderer)
    {
        Renderer = renderer;
    }

    public abstract void Draw();
}

public class Circle : Shape
{
    public Circle(IRenderer renderer) : base(renderer) { }
    public override void Draw() => Renderer.Render("Circle");
}

public class Square : Shape
{
    public Square(IRenderer renderer) : base(renderer) { }
    public override void Draw() => Renderer.Render("Square");
}

public class Triangle : Shape
{
    public Triangle(IRenderer renderer) : base(renderer) { }
    public override void Draw() => Renderer.Render("Triangle");
}

// ---------- Task 4: Proxy ----------
public interface ISmartTextReader
{
    char[][] ReadText(string path);
}

public class SmartTextReader : ISmartTextReader
{
    public char[][] ReadText(string path)
    {
        var lines = File.ReadAllLines(path);
        var result = new char[lines.Length][];
        for (var i = 0; i < lines.Length; i++)
        {
            result[i] = lines[i].ToCharArray();
        }

        return result;
    }
}

public class SmartTextChecker : ISmartTextReader
{
    private readonly ISmartTextReader _reader;

    public SmartTextChecker(ISmartTextReader reader)
    {
        _reader = reader;
    }

    public char[][] ReadText(string path)
    {
        Console.WriteLine($"Opening file: {path}");
        var data = _reader.ReadText(path);
        Console.WriteLine("File read successfully.");
        Console.WriteLine($"Lines: {data.Length}");
        Console.WriteLine($"Chars: {data.Sum(line => line.Length)}");
        Console.WriteLine("Closing file.");
        return data;
    }
}

public class SmartTextReaderLocker : ISmartTextReader
{
    private readonly ISmartTextReader _reader;
    private readonly Regex _blockedPattern;

    public SmartTextReaderLocker(ISmartTextReader reader, string blockedPattern)
    {
        _reader = reader;
        _blockedPattern = new Regex(blockedPattern, RegexOptions.IgnoreCase);
    }

    public char[][] ReadText(string path)
    {
        if (_blockedPattern.IsMatch(path))
        {
            Console.WriteLine("Access denied!");
            return Array.Empty<char[]>();
        }

        return _reader.ReadText(path);
    }
}

// ---------- Tasks 5 & 6: Composite + Flyweight ----------
public abstract class LightNode
{
    public abstract string OuterHtml();
    public abstract string InnerHtml();
}

public class LightTextNode : LightNode
{
    private readonly string _text;

    public LightTextNode(string text)
    {
        _text = text;
    }

    public override string OuterHtml() => _text;
    public override string InnerHtml() => _text;
}

public class LightElementStyle
{
    public string Tag { get; }
    public DisplayType Display { get; }
    public ClosingType Closing { get; }

    public LightElementStyle(string tag, DisplayType display, ClosingType closing)
    {
        Tag = tag;
        Display = display;
        Closing = closing;
    }
}

public static class LightElementStyleFactory
{
    private static readonly Dictionary<string, LightElementStyle> Cache = new();

    public static LightElementStyle Get(string tag, DisplayType display, ClosingType closing)
    {
        var key = $"{tag}|{display}|{closing}";
        if (!Cache.TryGetValue(key, out var style))
        {
            style = new LightElementStyle(tag, display, closing);
            Cache[key] = style;
        }

        return style;
    }
}

public enum DisplayType { Block, Inline }
public enum ClosingType { SelfClosing, WithClosingTag }

public class LightElementNode : LightNode
{
    private readonly string _tag;
    private readonly DisplayType _displayType;
    private readonly ClosingType _closingType;
    private readonly List<string> _cssClasses = new();
    private readonly List<LightNode> _children = new();

    public LightElementNode(string tag, DisplayType displayType, ClosingType closingType)
    {
        _tag = tag;
        _displayType = displayType;
        _closingType = closingType;
    }

    public virtual int ChildrenCount => _children.Count;
    public virtual string Tag => _tag;
    public virtual DisplayType Display => _displayType;
    public virtual ClosingType Closing => _closingType;

    public void AddClass(string cssClass) => _cssClasses.Add(cssClass);
    public void AddChild(LightNode node) => _children.Add(node);

    public override string InnerHtml() => string.Concat(_children.Select(c => c.OuterHtml()));

    public override string OuterHtml()
    {
        var classes = _cssClasses.Count == 0 ? "" : $" class=\"{string.Join(" ", _cssClasses)}\"";
        if (Closing == ClosingType.SelfClosing)
        {
            return $"<{Tag}{classes}/>";
        }

        return $"<{Tag}{classes}>{InnerHtml()}</{Tag}>";
    }
}

public class LightElementNodeFlyweight : LightElementNode
{
    private readonly LightElementStyle _style;

    public LightElementNodeFlyweight(LightElementStyle style) : base(style.Tag, style.Display, style.Closing)
    {
        _style = style;
    }

    public override string Tag => _style.Tag;
    public override DisplayType Display => _style.Display;
    public override ClosingType Closing => _style.Closing;
}

public static class Program
{
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("Lab 3");

        Task1Adapter();
        Task2Decorator();
        Task3Bridge();
        Task4Proxy();
        Task5Composite();
        Task6Flyweight();
    }

    private static void Task1Adapter()
    {
        Console.WriteLine("\nTask 1: Adapter");
        var logger = new Logger();
        logger.Log("Regular log");
        logger.Warn("Warning log");
        logger.Error("Error log");

        var logFile = Path.Combine(Environment.CurrentDirectory, "filelog.txt");
        var fileLogger = new FileLoggerAdapter(new FileWriter(logFile));
        fileLogger.Log("File logger info");
        fileLogger.Warn("File logger warn");
        fileLogger.Error("File logger error");
        Console.WriteLine($"File logger written to: {logFile}");
    }

    private static void Task2Decorator()
    {
        Console.WriteLine("\nTask 2: Decorator");
        Hero hero = new Warrior();
        hero = new SwordDecorator(hero);
        hero = new ArmorDecorator(hero);
        hero = new ArtifactDecorator(hero);
        Console.WriteLine(hero.GetDescription());
        Console.WriteLine($"Total power: {hero.Power}");
    }

    private static void Task3Bridge()
    {
        Console.WriteLine("\nTask 3: Bridge");
        var vector = new VectorRenderer();
        var raster = new RasterRenderer();

        Shape[] shapes =
        {
            new Circle(vector),
            new Square(raster),
            new Triangle(raster),
            new Triangle(vector)
        };

        foreach (var shape in shapes)
        {
            shape.Draw();
        }
    }

    private static void Task4Proxy()
    {
        Console.WriteLine("\nTask 4: Proxy");
        var demoFile = Path.Combine(Environment.CurrentDirectory, "sample.txt");
        File.WriteAllLines(demoFile, new[] { "First line", "Second line", "Third line" });

        ISmartTextReader reader = new SmartTextReader();
        ISmartTextReader checker = new SmartTextChecker(reader);
        checker.ReadText(demoFile);

        ISmartTextReader locker = new SmartTextReaderLocker(reader, @"secret|blocked");
        locker.ReadText("blocked_file.txt");
        var openData = locker.ReadText(demoFile);
        Console.WriteLine($"Allowed file rows: {openData.Length}");
    }

    private static void Task5Composite()
    {
        Console.WriteLine("\nTask 5: Composite");
        var ul = new LightElementNode("ul", DisplayType.Block, ClosingType.WithClosingTag);
        ul.AddClass("simple-list");

        for (var i = 1; i <= 3; i++)
        {
            var li = new LightElementNode("li", DisplayType.Block, ClosingType.WithClosingTag);
            li.AddChild(new LightTextNode($"Item {i}"));
            ul.AddChild(li);
        }

        Console.WriteLine("innerHTML:");
        Console.WriteLine(ul.InnerHtml());
        Console.WriteLine("outerHTML:");
        Console.WriteLine(ul.OuterHtml());
        Console.WriteLine($"Children: {ul.ChildrenCount}");
    }

    private static void Task6Flyweight()
    {
        Console.WriteLine("\nTask 6: Flyweight");

        var bookLines = new[]
        {
            "The Title Of Book",
            "Chapter One",
            "  Indented quote line",
            "This is a regular paragraph with more than twenty symbols.",
            "Short subtitle",
            "Another paragraph of the text for demonstration."
        };

        var before = MeasureAllocatedBytes(() => BuildBookTree(bookLines, useFlyweight: false));
        var withFlyweight = BuildBookTree(bookLines, useFlyweight: true);
        var after = MeasureAllocatedBytes(() => BuildBookTree(bookLines, useFlyweight: true));

        Console.WriteLine($"Memory without flyweight (approx): {before} bytes");
        Console.WriteLine($"Memory with flyweight (approx): {after} bytes");
        Console.WriteLine("Generated HTML:");
        Console.WriteLine(withFlyweight.OuterHtml());
    }

    private static LightElementNode BuildBookTree(IEnumerable<string> lines, bool useFlyweight)
    {
        var root = useFlyweight
            ? new LightElementNodeFlyweight(LightElementStyleFactory.Get("div", DisplayType.Block, ClosingType.WithClosingTag))
            : new LightElementNode("div", DisplayType.Block, ClosingType.WithClosingTag);

        var index = 0;
        foreach (var line in lines)
        {
            var tag = ResolveTag(index, line);
            var node = CreateElement(tag, useFlyweight);
            node.AddChild(new LightTextNode(line.TrimEnd()));
            root.AddChild(node);
            index++;
        }

        return root;
    }

    private static string ResolveTag(int index, string line)
    {
        if (index == 0) return "h1";
        if (line.Length < 20) return "h2";
        if (line.Length > 0 && char.IsWhiteSpace(line[0])) return "blockquote";
        return "p";
    }

    private static LightElementNode CreateElement(string tag, bool useFlyweight)
    {
        if (useFlyweight)
        {
            return new LightElementNodeFlyweight(
                LightElementStyleFactory.Get(tag, DisplayType.Block, ClosingType.WithClosingTag));
        }

        return new LightElementNode(tag, DisplayType.Block, ClosingType.WithClosingTag);
    }

    private static long MeasureAllocatedBytes(Action action)
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        var start = GC.GetTotalMemory(true);
        action();
        var end = GC.GetTotalMemory(true);
        return Math.Max(0, end - start);
    }
}
