// thats it...
// i literally made
// THE MOST EPIC LYRICS KNOWN TO MAN
// USING NOTHING BUT CONSOLE APP AND C# IN MY HAND...

using System;
using System.Diagnostics;
using System.Threading;

class Program
{
    static void Main()
    {
        Console.Title = "epic lyric";
        
        Console.Clear();
        Console.WriteLine("tell me if the link is opened");
        Console.WriteLine("and press any key at the perfect moment so this console can cook");

        Process.Start(new ProcessStartInfo
        {
            FileName = "https://youtu.be/5uavKGhba1w?si=kv_K9kx0h7a2an4-", // youtube url link to the actual floweys face off song
            UseShellExecute = true
        });

        Console.ReadKey(true);
        RunNow();
    }

    static void type(string text, int delay = 20)
    {
        foreach(char c in text)
        {
            Console.Write(c);
            Thread.Sleep(delay);
        }
    }

    static void instatype(string text)
    {
        Console.Write(text);
    }

    static void pause(bool newline = true, int delay = 125)
    {
        if (newline)
        {
            Console.WriteLine();
        }
        Thread.Sleep(delay);
    }

    static void cls()
    {
        Console.Clear();
    }

    static void RunNow() // ey we've got right timing for the song :D
    {
        Console.CursorVisible = false;
        Console.ForegroundColor = ConsoleColor.White;
        cls();

        type("* it's bout DRIVE");
        pause();

        type("* it's bout POWER");
        pause();

        cls();

        type("* we stay HUNGRY");
        pause();

        type("* we DEVOUR");
        pause();

        cls();

        type("* put it in the work, ");
        pause(false, 100);

        type("put it in the hours, ");
        pause(false, 100);

        type("and take what's OURS");
        pause(false, 25);

        cls();

        type("(AHOO)");
        pause(true, 25);

        cls();

        type("* Black and Samoan in my VEIN");
        pause();

        cls();

        type("* my culture bangin with STRANGE");
        pause();

        cls();

        type("* i change the game, so what's my ");
        pause(false, 150);
        instatype("mother");
        pause(false, 125);
        instatype("fvckin ");
        pause(false, 125);
        instatype("name?");
        pause(true, 170);

        cls();

        Console.ForegroundColor = ConsoleColor.Cyan;

        type("* ROCK", 30);

        pause(true, 990);

        cls();
        Console.ForegroundColor = ConsoleColor.White;

        type("* DESECRATION");
        pause();

        type("* DEFAMATION");
        pause();

        cls();

        type("* IF YOU WANNA BRING IT TO THE MASSES");
        pause();

        cls();

        type("* FACE TO FACE, NOW WE'RE ESCALATIN");
        pause();

        cls();

        type("* WHEN I HAVE TO PUT THE BOOTS IN THE @SSES", 20);
        pause(true, 115);

        cls();

        type("* MEAN ON YA");
        pause();

        cls();

        type("* LIKE A DREAM WHEN IM RUMBLIN UR GONNA SCREAM MAM");
        pause(true, 115);

        cls();

        type("* SO BRING DRAMA TO THE KING BRAHAMA");
        pause(true, 115);

        Console.ForegroundColor = ConsoleColor.DarkMagenta;

        type("* THEN WHAT??", 18);
        pause();

        cls();
        Console.ForegroundColor = ConsoleColor.White;

        type("COMING AT YOU WITH EXCA-");
        pause(true, 140);

        cls();

        Console.ForegroundColor = ConsoleColor.DarkGray;

        instatype("* (rock turns into frisk in the most diabolical way possible)");

        Console.ReadKey(true);
        Console.ResetColor();
        return;
    }
}