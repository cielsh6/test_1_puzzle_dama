using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MPG
{
    public sealed class VFXRunner : MonoBehaviour
    {
        public static VFXRunner Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        /// <summary>
        /// 라인클리어 연출(플래시/파편) 재생 후 onComplete 호출.
        /// </summary>
        public void PlayLineClearVFX(
            List<(int r, int c)> toClear,
            Func<int, int, bool> isBreakableCell, // (r,c)에서 "블록(1)"인지 판단
            Action onComplete,
            float flashDuration = 0.4f,
            float particlesLife = 0.5f)
        {
            StartCoroutine(CoPlay(toClear, isBreakableCell, onComplete, flashDuration, particlesLife));
        }

        private IEnumerator CoPlay(
            List<(int r, int c)> toClear,
            Func<int, int, bool> isBreakableCell,
            Action onComplete,
            float flashDuration,
            float particlesLife)
        {
            // 입력 잠금(연출 중)
            InputGate.Lock();

            var boardView = FindFirstObjectByType<PuzzleBoardView>();
            if (boardView != null)
                boardView.FlashCells(toClear, flashDuration);

            var burst = FindFirstObjectByType<UIParticleBurst>();
            if (burst != null && boardView != null)
            {
                foreach (var (r, c) in toClear)
                {
                    if (!isBreakableCell(r, c)) continue;
                    burst.BurstAtCell(boardView.GetCellRect(r, c));
                }
            }

            // 플래시/파편이 끝날 때까지 대기 (둘 중 긴 쪽)
            float wait = Mathf.Max(flashDuration, particlesLife);
            yield return new WaitForSeconds(wait);

            InputGate.Unlock();
            onComplete?.Invoke();
        }
    }
}
