using System;
using System.Collections.Generic;
using BmcArcade.Economy;
using UnityEngine;

namespace BmcArcade.Core
{
    public class OvertakeManager : MonoBehaviour
    {
        private enum NearMissSide
        {
            Left,
            Right
        }

        private sealed class NearMissTrack
        {
            public int ObstacleId;
            public float EnterPlayerZ;
            public bool HitPlayer;
            public NearMissSide Side;
        }

        [Header("References")]
        [SerializeField] private PlayerController playerController;
        [SerializeField] private CoinWallet coinWallet;

        [Header("Combo Rules")]
        [SerializeField] private int baseCoinReward = 1;
        [SerializeField] private int maxComboMultiplier = 3;
        [SerializeField] private float comboWindowSeconds = 1.8f;
        [SerializeField] private float highSpeedThreshold = 36f;
        [SerializeField] private float passBehindDistance = 1.2f;

        private readonly Dictionary<int, NearMissTrack> activeTracks = new Dictionary<int, NearMissTrack>(32);
        private float lastScoreTime = -999f;
        private int currentMultiplier = 1;

        public int CurrentMultiplier => currentMultiplier;

        public event Action<int, int> OnNearMissScored;
        public event Action<int> OnComboChanged;

        private void OnEnable()
        {
            if (playerController != null)
            {
                playerController.OnObstacleContact += HandleObstacleContact;
                playerController.OnCrashed += HandlePlayerCrashed;
            }

            ResetComboAndTracks();
        }

        private void OnDisable()
        {
            if (playerController != null)
            {
                playerController.OnObstacleContact -= HandleObstacleContact;
                playerController.OnCrashed -= HandlePlayerCrashed;
            }

            activeTracks.Clear();
        }

        private void Update()
        {
            if (playerController == null)
            {
                return;
            }

            if (playerController.IsBraking || playerController.CurrentSpeed < highSpeedThreshold)
            {
                ResetCombo();
            }
            else if (Time.time - lastScoreTime > comboWindowSeconds)
            {
                ResetCombo();
            }
        }

        public void RegisterTriggerEnter(Collider obstacle, bool isLeftSide)
        {
            if (!IsValidObstacle(obstacle))
            {
                return;
            }

            int id = obstacle.GetInstanceID();
            if (activeTracks.ContainsKey(id))
            {
                return;
            }

            activeTracks[id] = new NearMissTrack
            {
                ObstacleId = id,
                EnterPlayerZ = playerController.transform.position.z,
                Side = isLeftSide ? NearMissSide.Left : NearMissSide.Right
            };
        }

        public void RegisterTriggerExit(Collider obstacle, bool isLeftSide)
        {
            if (!IsValidObstacle(obstacle))
            {
                return;
            }

            int id = obstacle.GetInstanceID();
            if (!activeTracks.TryGetValue(id, out NearMissTrack track))
            {
                return;
            }

            activeTracks.Remove(id);

            if (track.HitPlayer)
            {
                return;
            }

            bool sideMatches = track.Side == (isLeftSide ? NearMissSide.Left : NearMissSide.Right);
            if (!sideMatches)
            {
                return;
            }

            bool isBehindPlayer = obstacle.transform.position.z < playerController.transform.position.z - passBehindDistance;
            if (!isBehindPlayer)
            {
                return;
            }

            AwardNearMiss();
        }

        public void NotifyObstacleDespawn(Collider obstacle)
        {
            if (obstacle == null)
            {
                return;
            }

            activeTracks.Remove(obstacle.GetInstanceID());
        }

        private bool IsValidObstacle(Collider obstacle)
        {
            return obstacle != null && playerController != null && obstacle.CompareTag("Obstacle");
        }

        private void AwardNearMiss()
        {
            bool comboEligible = !playerController.IsBraking && playerController.CurrentSpeed >= highSpeedThreshold;
            if (!comboEligible)
            {
                currentMultiplier = 1;
            }
            else if (Time.time - lastScoreTime <= comboWindowSeconds)
            {
                currentMultiplier = Mathf.Min(currentMultiplier + 1, maxComboMultiplier);
            }
            else
            {
                currentMultiplier = 1;
            }

            int coin = Mathf.Max(1, baseCoinReward) * currentMultiplier;
            coinWallet?.AddCoins(coin);

            lastScoreTime = Time.time;
            OnNearMissScored?.Invoke(currentMultiplier, coin);
            OnComboChanged?.Invoke(currentMultiplier);
        }

        private void HandleObstacleContact(Collider obstacle)
        {
            if (obstacle == null)
            {
                return;
            }

            int id = obstacle.GetInstanceID();
            if (activeTracks.TryGetValue(id, out NearMissTrack track))
            {
                track.HitPlayer = true;
            }
        }

        private void HandlePlayerCrashed()
        {
            ResetComboAndTracks();
        }

        private void ResetComboAndTracks()
        {
            ResetCombo();
            activeTracks.Clear();
        }

        private void ResetCombo()
        {
            if (currentMultiplier != 1)
            {
                currentMultiplier = 1;
                OnComboChanged?.Invoke(currentMultiplier);
            }
        }
    }
}
