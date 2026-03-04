using System;
using UnityEngine;

namespace DefaultNamespace
{
    public class SoundManager : MonoBehaviour
    {
        public static SoundManager Instance { get; private set; }
        
        private AudioSource _audioSource;
        
        public AudioClip gameConcludeClip;
        public AudioClip newMapClip;
        public AudioClip moveClip;
        
        public enum SFX
        {
            GameConclude,
            NewMap,
            Move,
        }

        private void Awake()
        {
            if (Instance != null) {
                Destroy(this);
                return;
            }

            Instance = this;
            
            _audioSource = gameObject.AddComponent<AudioSource>();
        }

        public void PlaySFX(SFX sfx)
        {
            switch (sfx) {
                case SFX.GameConclude:
                    _audioSource.PlayOneShot(gameConcludeClip);
                    break;
                case SFX.NewMap:
                    _audioSource.PlayOneShot(newMapClip);
                    break;
                case SFX.Move:
                    _audioSource.PlayOneShot(moveClip);
                    break;
            }
        }
    }
}