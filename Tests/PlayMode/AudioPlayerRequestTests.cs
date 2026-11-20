using System;
using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Player = Yvsim.AudioPlayer.AudioPlayer;

namespace Yvsim.AudioPlayer.Tests
{
    /// <summary>Regression coverage for replacing or canceling an in-flight audio request.</summary>
    public sealed class AudioPlayerRequestTests
    {
        private GameObject host;
        private Player player;
        private AudioClip directClip;
        private string wavPath;

        [SetUp]
        public void SetUp()
        {
            host = new GameObject("Audio request test");
            player = host.AddComponent<Player>();
            player.AudioSource.loop = true;
            directClip = AudioClip.Create("Direct request", 16000, 1, 16000, false);
            wavPath = Path.Combine(Application.temporaryCachePath, "yvsim-audio-" + Guid.NewGuid().ToString("N") + ".wav");
            using (BinaryWriter writer = new BinaryWriter(File.Create(wavPath)))
            {
                const int pcmBytes = 32000;
                writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
                writer.Write(36 + pcmBytes);
                writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
                writer.Write(16);
                writer.Write((short)1);
                writer.Write((short)1);
                writer.Write(16000);
                writer.Write(32000);
                writer.Write((short)2);
                writer.Write((short)16);
                writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));
                writer.Write(pcmBytes);
                writer.Write(new byte[pcmBytes]);
            }
        }

        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(host);
            UnityEngine.Object.DestroyImmediate(directClip);
            if (File.Exists(wavPath))
                File.Delete(wavPath);
        }

        [UnityTest]
        public IEnumerator DirectPlaySupersedesPendingExternalLoad()
        {
            bool canceledRequestFailed = false;
            player.PlayExternal(wavPath, AudioType.WAV, failedAction: _ => canceledRequestFailed = true);
            player.Play(directClip);

            yield return new WaitForSecondsRealtime(0.3f);

            Assert.That(player.CurrentClip, Is.SameAs(directClip));
            Assert.That(player.AudioSource.clip, Is.SameAs(directClip));
            Assert.That(player.State, Is.EqualTo(AudioPlayerState.Playing));
            Assert.That(canceledRequestFailed, Is.False, "A superseded request must not publish failure.");
        }

        [UnityTest]
        public IEnumerator StopCancelsPendingExternalLoad()
        {
            bool completed = false;
            bool failed = false;
            player.PlayExternal(wavPath, AudioType.WAV, () => completed = true, _ => failed = true);
            player.Stop();

            yield return new WaitForSecondsRealtime(0.3f);

            Assert.That(player.CurrentClip, Is.Null);
            Assert.That(player.AudioSource.clip, Is.Null);
            Assert.That(player.State, Is.EqualTo(AudioPlayerState.Stopped));
            Assert.That(completed || failed, Is.False);
        }
    }
}
