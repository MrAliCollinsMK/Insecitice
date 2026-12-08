using UnityEngine;

namespace Insecticide.Rts
{
    public enum PlayerRelationship { Neutral, Self, Ally, Enemy }

    [DisallowMultipleComponent]
    public sealed class RtsPlayer : MonoBehaviour
    {
        [Header("Player Identity")]
        [Tooltip("Unique player number within the match.")]
        [Min(0), SerializeField] private int playerId;

        [Tooltip("Shared faction data for this player.")]
        [SerializeField] private FactionDefinition faction;

        [Tooltip("Players on the same non-negative team are allied. Use -1 for no team.")]
        [Min(-1), SerializeField] private int team = -1;

        public int PlayerId => playerId;
        public FactionDefinition Faction => faction;
        public int Team => team;

        public PlayerRelationship RelationshipTo(RtsPlayer other)
        {
            if (other == null)
                return PlayerRelationship.Neutral;
            if (other == this)
                return PlayerRelationship.Self;
            if (team >= 0 && team == other.team)
                return PlayerRelationship.Ally;
            return PlayerRelationship.Enemy;
        }
    }
}
