using System;

namespace Garden.Core
{
    public enum BirdState { Idle, Wander, FollowPlayer, Rest }

    /// <summary>
    /// The brain of the bird (Tzofit), with no Unity objects so it can be unit tested.
    /// Idle: sits and looks around. Wander: flies short trips. FollowPlayer: comes along when the
    /// player is near. Rest: sleeps for a while after following for a long time.
    /// The bird never leaves the garden and nothing here can fail or punish the player.
    /// </summary>
    public sealed class BirdStateMachine
    {
        private readonly BirdSettings settings;

        public BirdState State { get; private set; }

        public float SecondsInState { get; private set; }

        /// <summary>Raised with (old state, new state) after every change.</summary>
        public event Action<BirdState, BirdState> StateChanged;

        public BirdStateMachine(BirdSettings settings, BirdState initial = BirdState.Idle)
        {
            this.settings = settings;
            State = initial;
        }

        /// <param name="deltaSeconds">Time since the last call.</param>
        /// <param name="distanceToPlayer">Distance between the bird and the player, in meters.</param>
        public void Tick(float deltaSeconds, float distanceToPlayer)
        {
            SecondsInState += deltaSeconds;
            switch (State)
            {
                case BirdState.Idle:
                    if (distanceToPlayer <= settings.followRadius) Enter(BirdState.FollowPlayer);
                    else if (SecondsInState >= settings.idleSeconds) Enter(BirdState.Wander);
                    break;
                case BirdState.Wander:
                    if (distanceToPlayer <= settings.followRadius) Enter(BirdState.FollowPlayer);
                    else if (SecondsInState >= settings.wanderSeconds) Enter(BirdState.Idle);
                    break;
                case BirdState.FollowPlayer:
                    if (SecondsInState >= settings.maxFollowSeconds) Enter(BirdState.Rest);
                    else if (distanceToPlayer > settings.loseRadius) Enter(BirdState.Wander);
                    break;
                case BirdState.Rest:
                    if (SecondsInState >= settings.restSeconds) Enter(BirdState.Idle);
                    break;
            }
        }

        private void Enter(BirdState next)
        {
            BirdState previous = State;
            State = next;
            SecondsInState = 0f;
            StateChanged?.Invoke(previous, next);
        }
    }
}
