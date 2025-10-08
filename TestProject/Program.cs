using System;
using System.Threading;

class HackerSimEffects
{
    static void Main()
    {
        // Random generator used across the app for non-deterministic effects
        Random rand = new Random();
        bool running = true;

        // Main menu loop — repeats until user chooses to exit
        while (running)
        {
            Console.Clear();
            WriteSlow("=== HACKER SIMULATOR ===\n", 25); // Fancy slow-printed title
            Console.WriteLine("1. Scan Network");
            Console.WriteLine("2. Brute-force Login");
            Console.WriteLine("3. Download Data");
            Console.WriteLine("4. Exit");
            Console.Write("Choose an action: ");
            string choice = Console.ReadLine();

            // Handle menu selection
            switch (choice)
            {
                case "1":
                    ScanNetwork(rand);
                    break;
                case "2":
                    BruteForce(rand);
                    break;
                case "3":
                    DownloadData();
                    break;
                case "4":
                    WriteSlow("\nDisconnecting from terminal...\n", 20);
                    Thread.Sleep(1000);
                    running = false; // exit condition
                    break;
                default:
                    Console.WriteLine("Invalid option. Try again.");
                    break;
            }

            // Pause before returning to menu so user can see output (unless exiting)
            if (running)
            {
                Console.WriteLine("\nPress any key to return to menu...");
                Console.ReadKey();
            }
        }
    }

    /// <summary>
    /// Writes text to the console character-by-character with a delay between characters.
    /// This creates a "typewriter" effect.
    /// </summary>
    /// <param name="text">Text to display</param>
    /// <param name="delay">Delay in milliseconds between characters (default 30ms)</param>
    static void WriteSlow(string text, int delay = 30)
    {
        foreach (char c in text)
        {
            Console.Write(c);
            Thread.Sleep(delay); // small pause to create the slow typing effect
        }
    }

    /// <summary>
    /// Simulates scanning a network by printing a few pseudo-random local IP addresses.
    /// Uses the Random instance passed in for variety.
    /// </summary>
    /// <param name="rand">Random instance for generating IP octets</param>
    static void ScanNetwork(Random rand)
    {
        Console.WriteLine("\n[ SCANNING NETWORK... ]\n");
        Thread.Sleep(1000); // simulate some processing time

        // Generate and display 5 pseudo-random local IPs (not contacting any real network)
        for (int i = 0; i < 5; i++)
        {
            // Construct a local IP string using the random instance
            string ip = $"192.168.{rand.Next(0, 255)}.{rand.Next(1, 255)}";
            WriteSlow($"[+] Host found: {ip}\n", 40);
        }
    }

    /// <summary>
    /// Simulates a brute-force login attempt by cycling through a set of common passwords.
    /// Asks the user for a target IP but does not perform any real network activity.
    /// </summary>
    /// <param name="rand">Random instance passed for consistency (not used inside now, but kept for potential future use)</param>
    static void BruteForce(Random rand)
    {
        Console.Write("\nTarget IP: ");
        string ip = Console.ReadLine(); // only used for display in this simulation

        WriteSlow($"Initiating brute-force attack on {ip}...\n", 25);

        // Example password list — this is purely illustrative for the simulation.
        string[] passwords = { "123456", "admin", "letmein", "root", "hunter2" };

        // Iterate through the list to display attempts (no real auth attempted)
        for (int i = 0; i < passwords.Length; i++)
        {
            WriteSlow($"Trying password: {passwords[i]}...\n", 40);
            Thread.Sleep(300); // small delay between attempts to simulate processing
        }

        Thread.Sleep(500);
        Console.ForegroundColor = ConsoleColor.Green;
        // Simulated successful login message (purely cosmetic)
        WriteSlow("\n[+] Access granted! Logged in as root.\n", 40);
        Console.ResetColor();
    }

    /// <summary>
    /// Simulates downloading data by displaying a progress bar and finishing with a "saved file" message.
    /// No network I/O is performed; this is text-only simulation.
    /// </summary>
    static void DownloadData()
    {
        Console.WriteLine("\n[ ESTABLISHING SECURE LINK TO REMOTE SERVER... ]");
        Thread.Sleep(1000); // simulate connection time
        WriteSlow("Downloading classified files...\n\n", 30);

        // Display a progress bar that updates from 0% to 100% in 5% increments
        for (int i = 0; i <= 100; i += 5)
        {
            // '#' characters represent progress; keep bar width consistent (20 chars)
            Console.Write($"Progress: [{new string('#', i / 5)}{new string(' ', 20 - (i / 5))}] {i}%\r");
            Thread.Sleep(100); // short delay to animate progress
        }

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        // Final message indicating a saved file path (simulated)
        WriteSlow("\n\n[+] Download complete. File saved to /home/user/secrets.zip\n", 30);
        Console.ResetColor();
    }
}

/*
Ethical note:
- This program is a simulator for learning UI/console effects (printing delays,
  progress bars, fake IPs. It does NOT perform any real network scanning, authentication,
  or file downloads. Do not use such code to attempt unauthorized access to systems — that is
  illegal and unethical. Use only for harmless demos.
*/
