namespace RoguelikeWPF.Models
{
    internal class PestovBoss : Skeleton
    {
        public PestovBoss()
            : base( "Пестов С––", 52, 18, 3, 15)
        {
        }

        public override bool IsBoss => true;
    }
}