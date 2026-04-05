//1
public class TV
{
    public void On()
    {
        Console.WriteLine("tv on");
    }
    public void Off()
    {
        Console.WriteLine("tv off");
    }
    public void SetChannel(int channel)
    {
        Console.WriteLine($"KAHAL {channel}");
    }
}
public class AudioSystem
{
    public void On()
    {
        Console.WriteLine("aduiosystem on");
    }
    public void Off()
    {
        Console.WriteLine("audiosystem off");
    }
    public void SetVolume(int level)
    {
        Console.WriteLine($"volume {level}");
    }
}
public class DVDPlayer
{
    public void Play()
    {
        Console.WriteLine("playing dvd");
    }
    public void Pause()
    {
        Console.WriteLine("pause dvd");
    }
    public void Stop()
    {
        Console.WriteLine("stop dvd");
    }
}
public class GameConsole
{
    public void On()
    {
        Console.WriteLine("game console on");
    }
    public void Off()
    {
        Console.WriteLine("game console off");
    }
    public void StartGame(string gameName)
    {
        Console.WriteLine($"game start: {gameName}.");
    }
}
public class HomeTheaterFacade
{
    private TV _tv;
    private AudioSystem _audio;
    private DVDPlayer _dvd;
    private GameConsole _gameConsole;
    public HomeTheaterFacade(TV tv, AudioSystem audio, DVDPlayer dvd, GameConsole gameConsole)
    {
        _tv = tv;
        _audio = audio;
        _dvd = dvd;
        _gameConsole = gameConsole;
    }
    public void WatchMovie(int channel, int volume)
    {
        Console.WriteLine("(watch movie)");
        _tv.On();
        _tv.SetChannel(channel);
        _audio.On();
        _audio.SetVolume(volume);
        _dvd.Play();
        Console.WriteLine("(absolute cinema started)");
    }
    public void EndMovie()
    {
        Console.WriteLine("(end movie)");
        _dvd.Stop();
        _audio.Off();
        _tv.Off();
        Console.WriteLine("(absolute cinema is over)");
    }
    public void PlayGame(string gameName, int volume)
    {
        Console.WriteLine($"(play game {gameName})");
        _tv.On();
        _audio.On();
        _audio.SetVolume(volume);
        _gameConsole.On();
        _gameConsole.StartGame(gameName);
        Console.WriteLine("(priyatnoy igry)");
    }
    public void ListenMusic(int channel, int volume)
    {
        Console.WriteLine("(listen music)");
        _tv.On();
        _tv.SetChannel(channel);
        _audio.On();
        _audio.SetVolume(volume);
        Console.WriteLine("(playing music)");
    }
    public void SetVolume(int level)
    {
        _audio.SetVolume(level);
    }
}

//2
public abstract class FileSystemComponent
{
    public string Name { get; protected set; }
    protected FileSystemComponent(string name)
    {
        Name = name;
    }
    public abstract void Display();
    public abstract int GetSize();
}
public class FileItem : FileSystemComponent
{
    private readonly int _size;

    public FileItem(string name, int size) : base(name)
    {
        _size = size;
    }
    public override void Display()
    {
        Console.WriteLine($"file name: {Name} (file size: {GetSize()} KB)");
    }
    public override int GetSize()
    {
        return _size;
    }
}
public class Directory : FileSystemComponent
{
    private List<FileSystemComponent> _components = new List<FileSystemComponent>();
    public Directory(string name) : base(name) { }
    public void Add(FileSystemComponent component)
    {
        if (_components.Contains(component))
        {
            Console.WriteLine($"'{component.Name}' already in folder '{Name}'");
            return;
        }
        _components.Add(component);
    }
    public void Remove(FileSystemComponent component)
    {
        if (!_components.Contains(component))
        {
            Console.WriteLine($"no component '{component.Name}' in folder '{Name}'.");
            return;
        }
        _components.Remove(component);
    }
    public override void Display()
    {
        Console.WriteLine($"folder name: {Name} (folder size: {GetSize()} KB)");

        foreach (var component in _components)
        {
            component.Display();
        }
    }
    public override int GetSize()
    {
        return _components.Sum(component => component.GetSize());
    }
}


class Program
{
    static void Main()
    {
        //1
        var tv = new TV();
        var audio = new AudioSystem();
        var dvd = new DVDPlayer();
        var console = new GameConsole();
        var homeTheater = new HomeTheaterFacade(tv, audio, dvd, console);
        homeTheater.WatchMovie(5, 30);
        homeTheater.EndMovie();
        homeTheater.PlayGame("Sonic X Shadow Generations", 25);
        homeTheater.ListenMusic(10, 20);
        homeTheater.SetVolume(15);

        //2
        var file1 = new FileItem("Document.docx", 150);
        var file2 = new FileItem("Photo.jpg", 3200);
        var file3 = new FileItem("Movie.mp4", 1500000);
        var file4 = new FileItem("Notes.txt", 10);
        var rootDir = new Directory("C:");
        var docsDir = new Directory("Documents");
        var mediaDir = new Directory("Media");
        docsDir.Add(file1);
        docsDir.Add(file4);
        mediaDir.Add(file2);
        mediaDir.Add(file3);
        rootDir.Add(docsDir);
        rootDir.Add(mediaDir);
        docsDir.Add(file1);
        docsDir.Remove(file4);
        rootDir.Display();
    }
}