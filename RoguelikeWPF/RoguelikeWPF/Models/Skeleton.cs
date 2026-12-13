namespace RoguelikeWPF.Models
{
    internal class Skeleton : Enemy
    {
        public Skeleton() : base("Skeleton", 40, 40, 10, 5)
        {
        }
        protected override bool IgnoresTargetProtection => true;
    }
}
