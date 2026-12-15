namespace RoguelikeWPF.Models
{
    internal class KowalskyBoss : Skeleton
    {
        public KowalskyBoss()
            : base("Ковальский", 100, 13, 7, 0)
        {
        }

        public override bool IsBoss => true;
    }
}