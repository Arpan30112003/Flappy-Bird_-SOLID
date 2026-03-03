using System;
using UnityEngine; 

public class ScoringZone : MonoBehaviour, IScore {

    private PlayerCollision playerCollision;

    private static int score;

    public static event EventHandler<OnScoreChangedEventArgs>OnScoreChanged;

    public class OnScoreChangedEventArgs : EventArgs {
        public int score;
    }

    public static void ResetScore() {
        score = 0;
    }

    public void IncrementScore() {
        score++;
        OnScoreChanged?.Invoke(null, new OnScoreChangedEventArgs {
            score = score
        });
    }
}