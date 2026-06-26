using System;
using System.IO;
using System.Media;

namespace MemoryRecall
{
    // Handles asynchronous audio playback for the application's media files.
    public class VoicePlayer
    {

        // Uses a try-catch block to prevent UI crashes if the file is missing.
        public void PlayGreeting()
        {
            try
            {
                // Looking precisely for "Voice Greeting.wav" with a space!
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Voice Greeting.wav");
                if (File.Exists(path))
                {
                    SoundPlayer voice_player = new SoundPlayer(path);
                    voice_player.LoadAsync();
                    voice_player.Play();
                }
            }
            catch
            {
                // Silently ignore audio errors in GUI
            }
        }
    }
}