using System;
using System.Media;
using System.IO;

namespace Assignment1
{
    public class AudioService
    {
        private string _audioFilePath;

        public AudioService()
        {
            _audioFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "greeting.wav");
        }

        public void PlayGreeting()
        {
            try
            {
                if (File.Exists(_audioFilePath))
                {
                    using (var soundPlayer = new SoundPlayer(_audioFilePath))
                    {
                        soundPlayer.PlaySync();
                    }
                }
                else
                {
                    Console.WriteLine("[Audio] File not found: " + _audioFilePath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("[Audio] Error: " + ex.Message);
            }
        }
    }
}