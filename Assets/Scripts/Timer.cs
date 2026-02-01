using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace eMeLDi.CoffeeTime
{
    public class Timer : MonoBehaviour
    {
        System.Timers.Timer systemTimer;

        int _minutes, _seconds, _hundredthSeconds;
        [SerializeField]
        TMP_Text _minutesText;
        [SerializeField]
        TMP_Text _secondsText;
        [SerializeField]
        TMP_Text _hundredthSecondsText;

        [SerializeField]
        TMP_Text _bloomText;
        [SerializeField]
        TMP_Text _firstPourText;
        [SerializeField]
        TMP_Text _secondPourText;
        [SerializeField]
        TMP_Text _waitText;

        [SerializeField]
        AudioSource _audioSource;
        [SerializeField]
        AudioClip _startAudio;
        [SerializeField]
        AudioClip _stopAudio;
        [SerializeField]
        AudioClip _warningAudio;
        [SerializeField]
        AudioClip _completeAudio;
        [SerializeField]
        AudioClip _waitAudio;

        [SerializeField]
        bool _timerIsRunning;
        [SerializeField]
        bool _waitHasPlayed;
        [SerializeField]
        Button _resetButton;

        [SerializeField]
        GameObject _calculatorPanel;

        private void Start()
        {
            systemTimer = new System.Timers.Timer(10);
            systemTimer.Elapsed += DecrementTimer;
            ResetTimer();
        }

        public void ResetTimer()
        {
            _minutes = 4;
            _seconds = 0;
            _hundredthSeconds = 0;
            UpdateTimerDisplay();

            _bloomText.gameObject.SetActive(false);
            _waitText.gameObject.SetActive(false);
            _firstPourText.gameObject.SetActive(false);
            _secondPourText.gameObject.SetActive(false);
        }

        void FixedUpdate()
        {
            if (_timerIsRunning)
            {
                CheckStatus();
                UpdateTimerDisplay();
            }
        }

        private void UpdateTimerDisplay()
        {
            _minutesText.text = _minutes.ToString("D2");
            _secondsText.text = _seconds.ToString("D2");
            _hundredthSecondsText.text = _hundredthSeconds.ToString("D2");
        }

        private bool BloomHasStarted => _minutes == 3 && _seconds <= 59 && _seconds > 45;
        private bool IsWaitingForFirstPour => _minutes == 3 && _seconds <= 45 && _seconds > 30;
        private bool IsTimeToWarnForFirstPour => _minutes == 3 && _seconds == 34 && _hundredthSeconds <= 50;
        private bool FirstPourHasStarted => _minutes == 3 && _seconds <= 29 && _seconds > 0;
        private bool IsWaitingForSecondPour => _minutes == 2 && _seconds <= 59 && _seconds > 30;
        private bool IsTimeToWarnForSecondPour => _minutes == 2 && _seconds == 34 && _hundredthSeconds <= 50;
        private bool SecondPourHasStarted => _minutes == 2 && _seconds <= 30 && _seconds > 0;
        private bool IsTimeToWaitForTheEnd => _minutes <= 1 && _seconds <= 59;
        private bool TimeHasExpired => _hundredthSeconds <= 0 && _seconds <= 0 && _minutes <= 0;

        private void CheckStatus()
        {
            if (BloomHasStarted && !_bloomText.isActiveAndEnabled)
            {
                _bloomText.gameObject.SetActive(true);
            }
            if (IsWaitingForFirstPour)
            {
                if (_bloomText.isActiveAndEnabled)
                    _bloomText.gameObject.SetActive(false);
                if (!_waitText.isActiveAndEnabled)
                    _waitText.gameObject.SetActive(true);

                if (!_audioSource.isPlaying && !_waitHasPlayed)
                {
                    _waitHasPlayed = true;
                    _audioSource.PlayOneShot(_waitAudio);
                }
            }
            if (IsTimeToWarnForFirstPour)
            {
                if (!_audioSource.isPlaying)
                    _audioSource.PlayOneShot(_warningAudio);
                _waitHasPlayed = false;
            }
            if (FirstPourHasStarted)
            {
                if (_waitText.isActiveAndEnabled)
                    _waitText.gameObject.SetActive(false);
                if (!_firstPourText.isActiveAndEnabled)
                    _firstPourText.gameObject.SetActive(true);
            }
            if (IsWaitingForSecondPour)
            {
                if (_firstPourText.isActiveAndEnabled)
                    _firstPourText.gameObject.SetActive(false);
                if (!_waitText.isActiveAndEnabled)
                    _waitText.gameObject.SetActive(true);
                if (!_audioSource.isPlaying && !_waitHasPlayed)
                {
                    _waitHasPlayed = true;
                    _audioSource.PlayOneShot(_waitAudio);
                }
            }
            if (IsTimeToWarnForSecondPour)
            {
                if (!_audioSource.isPlaying)
                    _audioSource.PlayOneShot(_warningAudio);
            }
            if (SecondPourHasStarted)
            {
                if (_waitText.isActiveAndEnabled)
                    _waitText.gameObject.SetActive(false);
                if (!_secondPourText.isActiveAndEnabled)
                    _secondPourText.gameObject.SetActive(true);
                _waitHasPlayed = false;
            }
            if (IsTimeToWaitForTheEnd)
            {
                _secondPourText.gameObject.SetActive(false);
                if (!_audioSource.isPlaying && !_waitHasPlayed)
                {
                    _waitHasPlayed = true;
                    _audioSource.PlayOneShot(_waitAudio);
                }
            }

            if (TimeHasExpired)
            {
                _hundredthSeconds = 0;
                Screen.sleepTimeout = SleepTimeout.SystemSetting;
                systemTimer.Stop();
                _resetButton.interactable = true;
                _timerIsRunning = false;
                if (!_audioSource.isPlaying)
                    _audioSource.PlayOneShot(_completeAudio);
            }
        }

        public void StartStopTimer()
        {
            if (!_timerIsRunning)
            {
                Screen.sleepTimeout = SleepTimeout.NeverSleep;
                _resetButton.interactable = false;
                systemTimer.Start();
                _audioSource.PlayOneShot(_startAudio);
                _calculatorPanel.SetActive(false);
                _timerIsRunning = true;
            }
            else
            {
                Screen.sleepTimeout = SleepTimeout.SystemSetting;
                _resetButton.interactable = true;
                systemTimer.Stop();
                _audioSource.PlayOneShot(_stopAudio);
                _calculatorPanel.SetActive(true);
                _timerIsRunning = false;
            }
        }

        void DecrementTimer(object sender, System.Timers.ElapsedEventArgs args)
        {
            _hundredthSeconds--;

            if (_hundredthSeconds < 0 && (_seconds > 0 || _minutes > 0))
            {
                _hundredthSeconds = 99;

                _seconds--;
            }

            if (_seconds < 0 && _minutes > 0)
            {
                _seconds = 59;
                _minutes--;
            }
            else if (_seconds < 0 && _minutes <= 0)
            {
                _seconds = 0;
            }

            if (_minutes < 0)
            {
                _minutes = 0;
            }
        }
    }
}

