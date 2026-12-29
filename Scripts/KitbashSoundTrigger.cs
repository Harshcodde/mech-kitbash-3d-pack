using UnityEngine;

namespace MechKitbashPack
{
    /// <summary>
    /// Drop onto any animated kitbash piece or the pack root with an AudioSource.
    /// Wire Unity Animation Events to these methods for synced mechanical SFX.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class KitbashSoundTrigger : MonoBehaviour
    {
        [Header("One-Shot Mechanical SFX")]
        [SerializeField] private AudioClip hydraulicHiss;
        [SerializeField] private AudioClip valveTurnCreak;
        [SerializeField] private AudioClip heavyHatchClank;
        [SerializeField] private AudioClip connectorLockClick;

        [Header("Continuous Gearbox / Fan Loop")]
        [SerializeField] private AudioClip gearboxWhirLoop;
        [SerializeField] private bool playLoopOnStart = true;
        [SerializeField, Range(0f, 1f)] private float loopVolume = 0.35f;

        private AudioSource _oneShotSource;
        private AudioSource _loopSource;

        private void Awake()
        {
            _oneShotSource = GetComponent<AudioSource>();
            _oneShotSource.playOnAwake = false;

            if (gearboxWhirLoop != null)
            {
                _loopSource = gameObject.AddComponent<AudioSource>();
                _loopSource.clip = gearboxWhirLoop;
                _loopSource.loop = true;
                _loopSource.volume = loopVolume;
                _loopSource.spatialBlend = _oneShotSource.spatialBlend;
                if (playLoopOnStart)
                {
                    _loopSource.Play();
                }
            }
        }

        public void PlayHydraulicHiss()    => PlayOneShot(hydraulicHiss);
        public void PlayValveTurn()        => PlayOneShot(valveTurnCreak);
        public void PlayHeavyHatchClank()  => PlayOneShot(heavyHatchClank);
        public void PlayConnectorLock()    => PlayOneShot(connectorLockClick);

        private void PlayOneShot(AudioClip clip)
        {
            if (clip != null)
            {
                _oneShotSource.PlayOneShot(clip);
            }
        }
    }
}
