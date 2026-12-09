using CSE3902Project.Game.Graphics;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Media;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class MusicFactory
{
    public static MusicFactory Instance { get; } = new MusicFactory();


    public Song _overworld;
    public Song _underground;
    public void LoadAllMusic(ContentManager content)
    {
        _overworld = content.Load<Song>("music/zOverworld");
        _underground = content.Load<Song>("music/zUnderground");
    }

    public void PlayOverworldMusic()
    {
        StopMusic();
        MediaPlayer.IsRepeating = true;
        MediaPlayer.Volume = 1f;
        MediaPlayer.Play(_overworld);
    }

    public void PlayUndergroundMusic()
    {
        StopMusic();
        MediaPlayer.IsRepeating = true;
        MediaPlayer.Volume = 1f;
        MediaPlayer.Play(_underground);
    }

    //true while the music is turned off with the M key or the options screen
    public bool IsMuted => MediaPlayer.Volume == 0.0f;

    public void ToggleMusic()
    {
        if(MediaPlayer.Volume == 0.0f)
        {
            MediaPlayer.Volume = 1f;
        }
        else
        {
            MediaPlayer.Volume = 0.0f;
        }
    }
    
    public static void StopMusic()
    {
        MediaPlayer.Stop();
    }
}
